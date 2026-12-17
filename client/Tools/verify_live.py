"""Smoke-test the Unity Menu with an isolated build of the unchanged API.

Supply a copy of Divine.Api.dll under art/.scratch, with its dependencies.
The Editor must have Menu open and be out of Play Mode. The operator can
advance this disposable match. Unity never receives its credentials.
"""
import argparse
import http.client
import json
import os
from pathlib import Path
import secrets
import socket
import subprocess
import tempfile
import time

repo=Path(__file__).resolve().parents[2]
project=repo/'client/Divine Eclipse'
cache=repo/'art/.scratch/journey'
target=cache/'live-check'
progress=target/'progress.txt'
address='127.0.0.1'

def port_number():
    with socket.socket() as sock:
        sock.bind((address,0))
        return sock.getsockname()[1]

def run(binary,work):
    port=port_number()
    operator=secrets.token_hex(32)
    settings=dict(os.environ,DIVINE_HOST=address,DIVINE_PORT=str(port),Clock='manual',BotFillSeconds='20',
                  OperatorKey=operator,Database='Data Source='+str(work/'sandbox.db'),
                  ASPNETCORE_ENVIRONMENT='Production',DOTNET_CLI_TELEMETRY_OPTOUT='1')
    # The development API searches for .env in its working directory and parents.
    (work/'.env').write_text('')
    def call(path,body=None):
        link=http.client.HTTPConnection(address,port,timeout=6)
        try:
            headers={'Content-Type':'application/json'}
            if path.startswith('/operator/'):headers['X-Operator-Key']=operator
            link.request('GET' if body is None else 'POST',path,None if body is None else json.dumps(body),headers)
            r=link.getresponse()
            response=r.read()
            if r.status!=200:
                raise RuntimeError(f'{path} HTTP {r.status} {response[:120]!r}')
            return json.loads(response)
        finally:
            link.close()
    def clock(dt):return call('/operator/clock/advance',{'seconds':dt})
    def wait(mark,seconds=60):
        until=time.monotonic()+seconds
        while time.monotonic()<until:
            report=progress.read_text()
            if 'FAIL' in report:raise RuntimeError(report[-1300:])
            if mark in report:return
            time.sleep(.08)
        raise TimeoutError(f'{mark} | '+progress.read_text()[-550:])

    target.mkdir(parents=True,exist_ok=True)
    (target/'port').write_text(str(port))
    (target/'identity').write_text('unity'+secrets.token_hex(5))
    report=['Integration | Menu UI → LiveBackend → unmodified Divine.Api on loopback',
            'Temporary SQLite, development signatures and simulated test USDC only.',
            'No server settings or operator key are stored in this report.']
    with (target/'service.log').open('w') as log:
        api=subprocess.Popen(['dotnet',str(binary)],env=settings,cwd=work,stdout=log,stderr=subprocess.STDOUT)
        try:
            for _ in range(100):
                if api.poll() is not None:raise RuntimeError('API exited. Inspect the local service log.')
                try:
                    config=call('/config')
                    break
                except ConnectionError:time.sleep(.1)
            else:raise TimeoutError('API start')
            clock(int(time.time()))
            report.append('Advertised rules '+json.dumps(config,sort_keys=True))
            request=project/'Temp/verify-live.cs'
            request.write_text('return DivineEclipse.Tools.JourneyRecorder.Start("live-check");\n')
            subprocess.run(['unity','command','script','eval','--file',str(request)],cwd=project,
                           env=dict(os.environ,UNITY_PROJECT_PATH=str(project)),timeout=75,check=True)
            wait('stream rejoined',95)
            rows=call('/operator/matches')
            assert len(rows)==1 and rows[0]['state']=='Preparation'
            mid=rows[0]['id']
            report.append('Manual test clock advances from preparation to sudden death. Commands and snapshots are real WebSocket messages.')
            clock(config['preparationSeconds'])
            wait('received combat')
            clock(config['combatEndSeconds']-config['preparationSeconds'])
            wait('received sudden')
            clock(config['suddenDeathSeconds'])
            wait('waiting on operator')
            # CombatHub must place survivors before the operator completes the match.
            time.sleep(.4)
            result=call('/operator/matches/'+mid+'/finish',{})
            detail=call('/operator/matches/'+mid)
            assert result['state']=='Settled' and len(result['standings'])==config['roomSize']
            assert all(v==0 for v in detail['balances'].values()),detail['balances']
            report.append(f"Isolated operator finished {mid} after all {len(result['standings'])} places were decided.")
            report.append(f"Ledger entries {detail['events']}. All {len(detail['balances'])} remaining balances equal zero.")
            wait('\nPASS')
            report.append(progress.read_text().strip())
        finally:
            api.terminate()
            try:api.wait(5)
            except subprocess.TimeoutExpired:
                api.kill()
                api.wait()
    log=(target/'service.log').read_text()
    if 'fail:' in log or 'Unhandled exception' in log or 'Realtime failure:' in log:raise RuntimeError('API logged an error. See local service.log.')
    print('\n'.join(report))
    (repo/'art/evidence/ui/live-api.txt').write_text('\n'.join(report)+'\n')

if __name__=='__main__':
    args=argparse.ArgumentParser()
    args.add_argument('assembly',type=Path)
    binary=args.parse_args().assembly.resolve()
    if not binary.is_file() or binary.name!='Divine.Api.dll' or repo/'art/.scratch' not in binary.parents:
        raise ValueError('Use the compiled copy in art/.scratch')
    with tempfile.TemporaryDirectory(dir=cache) as tmp:
        run(binary,Path(tmp))
