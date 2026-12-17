using System.Net;
using System.Net.Http.Json;
using Divine.Api.Logging;
using Serilog.Events;
using Serilog.Parsing;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiLogTests
    {
        static LogEvent Line(LogEventLevel level, string text) =>
            new(DateTimeOffset.UtcNow, level, null, new MessageTemplateParser().Parse(text), Array.Empty<LogEventProperty>());

        [Fact]
        public void TheRingKeepsOnlyTheNewestLines()
        {
            var ring = new RingBufferSink(3);
            for (int i = 1; i <= 5; i++) ring.Emit(Line(LogEventLevel.Information, "line " + i));

            var lines = ring.Read(10, null, null, 0);

            Assert.Equal(new[] { "line 5", "line 4", "line 3" }, lines.Select(l => l.Message));
        }

        [Fact]
        public void ReadingFiltersByLevelTextAndLastSeen()
        {
            var ring = new RingBufferSink(10);
            ring.Emit(Line(LogEventLevel.Debug, "quiet read"));
            ring.Emit(Line(LogEventLevel.Warning, "payment refused"));
            ring.Emit(Line(LogEventLevel.Information, "login ok"));

            Assert.Single(ring.Read(10, "Warning", null, 0));
            Assert.Equal("login ok", ring.Read(10, null, "LOGIN", 0).Single().Message);
            Assert.Single(ring.Read(10, null, null, after: 2));
        }

        [Fact]
        public async Task LogsNeedTheOperatorKey()
        {
            using var rig = new ApiRig();

            Assert.Equal(HttpStatusCode.Unauthorized, (await rig.Anonymous().GetAsync("/operator/logs")).StatusCode);
        }

        [Fact]
        public async Task ALoginLeavesALineAndEveryAnswerCarriesARequestId()
        {
            using var rig = new ApiRig();
            var response = await rig.Anonymous().GetAsync("/config");

            await rig.Login("hera-wallet-1234567890");
            var lines = await rig.Operator.GetFromJsonAsync<List<LogLine>>("/operator/logs?contains=Login%20ok");

            Assert.True(response.Headers.Contains("X-Request-Id"));
            Assert.Contains(lines!, l => l.Message.Contains("hera..7890"));
        }
    }
}
