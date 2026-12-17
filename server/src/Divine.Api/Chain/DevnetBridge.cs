using System.Diagnostics;
using System.Text.Json;

namespace Divine.Api.Chain
{
    // Keep one private, serialized sender. Process arguments, logs and the public API contain no keys.
    public sealed class DevnetBridge(IConfiguration config) : IRollup, IDisposable
    {
        public const string ProgramId="A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9";
        public const string Authority="C6sL4cbD5tXUfVk1mzc7ry6HeTQwQkbUMx2pQGcDQGf9";
        public const string Endpoint="https://devnet-us.magicblock.app";
        private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web);
        private readonly SemaphoreSlim _gate=new(1,1);
        private FileStream? _lease;
        private Process? _node;

        private Process Start()
        {
            var script=Path.GetFullPath(config["BridgePath"]??Path.Combine(AppContext.BaseDirectory,
                "../../../../../tools/chain/worker.mjs"));
            if(!File.Exists(script))throw new IOException("BRIDGE_MISSING");
            string folder=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(script)!,"../../secrets"));
            _lease??=new FileStream(Path.Combine(folder,"sender.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
            var info=new ProcessStartInfo("node")
            {
                RedirectStandardInput=true, RedirectStandardOutput=true, RedirectStandardError=true,
                UseShellExecute=false, WorkingDirectory=Path.GetDirectoryName(script)!
            };
            info.Environment.Clear();
            info.Environment["PATH"]=Environment.GetEnvironmentVariable("PATH");
            info.ArgumentList.Add(script);
            info.ArgumentList.Add("devnet-stdio");
            var child=Process.Start(info)??throw new IOException("BRIDGE_START");
            child.ErrorDataReceived+=(_,_)=>{};
            child.BeginErrorReadLine();
            return child;
        }

        public async Task<RollupReply> Request(RollupCall call,CancellationToken stop)
        {
            await _gate.WaitAsync(stop);
            try
            {
                if(_node==null||_node.HasExited){CloseNode();_node=Start();}
                using var limit=CancellationTokenSource.CreateLinkedTokenSource(stop);
                limit.CancelAfter(TimeSpan.FromSeconds(24));
                await _node.StandardInput.WriteLineAsync(JsonSerializer.Serialize(call,Json).AsMemory(),limit.Token);
                string? line=await _node.StandardOutput.ReadLineAsync(limit.Token);
                if(line==null||line.Length>32000)throw new IOException("BRIDGE_REPLY");
                var reply=JsonSerializer.Deserialize<RollupReply>(line,Json)??throw new IOException("BRIDGE_REPLY");
                if(reply.Error.Length==0)return reply;
                if(reply.Error is "PROGRAM_MISMATCH" or "TRANSACTION_MISMATCH" or "TOKEN_MISMATCH" or "COMMIT_MISMATCH" or
                    "PROOF_MISMATCH" or "BAD_LAYOUT" or "WRONG_CLUSTER" or "WRONG_VALIDATOR" or
                    "INVALID_WIRE" or "INVALID_SIGNATURE" or "MESSAGE_MISMATCH" or "TREASURY_MISMATCH" or "INCOMPLETE_ACCOUNTS")
                    throw new InvalidDataException(reply.Error);
                throw new IOException(reply.Error);
            }
            catch(Exception e) when(e is OperationCanceledException or JsonException or InvalidOperationException)
            {
                CloseNode();
                stop.ThrowIfCancellationRequested();
                throw new IOException("BRIDGE_TIMEOUT");
            }
            finally { _gate.Release(); }
        }

        private void CloseNode()
        {
            if(_node==null)return;
            if(!_node.HasExited){_node.Kill();_node.WaitForExit();}
            _node.Dispose();
            _node=null;
        }

        public void Dispose()
        {
            CloseNode();
            _lease?.Dispose();
            _gate.Dispose();
        }
    }
}
