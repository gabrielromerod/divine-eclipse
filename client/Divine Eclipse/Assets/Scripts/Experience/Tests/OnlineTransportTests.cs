using System;
using NUnit.Framework;
using DivineEclipse.Net;

namespace DivineEclipse.Experience.Tests
{
    public sealed class OnlineTransportTests
    {
        [TestCase("localhost:5199","http://localhost:5199")]
        [TestCase("http://127.0.0.1:5199/","http://127.0.0.1:5199")]
        [TestCase("HTTPS://TEST.invalid/","https://test.invalid")]
        [TestCase("play.invalid","https://play.invalid")]
        public void Origin(string value,string expected)=>Assert.That(ServerAddress.Normalize(value),Is.EqualTo(expected));

        [TestCase("http://play.invalid")]
        [TestCase("http://127.0.0.1.invalid:5199")]
        [TestCase("http://localhost@play.invalid")]
        [TestCase("https://admin@play.invalid")]
        [TestCase("https://play.invalid/operator")]
        [TestCase("https://play.invalid/?api=123")]
        [TestCase("https://play.invalid/#fragment")]
        [TestCase("file:///tmp/api")]
        public void Reject(string value)=>Assert.Throws<ArgumentException>(()=>ServerAddress.Normalize(value));
    }
}
