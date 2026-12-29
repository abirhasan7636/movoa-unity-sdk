using NUnit.Framework;

namespace Movoa.Video.Tests
{
    public class MovoaShotSpecTests
    {
        [Test]
        public void ArchVizWalkthroughPresetValidatesAndSerializes()
        {
            var spec = MovoaShotSpec.CreateArchVizWalkthrough("modern kitchen with skylight", "https://cdn.example.com/kitchen.jpg", "16:9", 8);
            Assert.IsTrue(spec.TryValidate(out string err), err);
            string json = spec.ToRequestJson();
            Assert.IsTrue(json.Contains("\"model\":\"minimax-h3\""));
            Assert.IsTrue(json.Contains("\"duration\":8"));
            Assert.IsTrue(json.Contains("\"sound\":true"));
            Assert.IsTrue(json.Contains("\"audio_mode\":\"ambient_only\""));
            Assert.IsTrue(json.Contains("\"image_url\":\"https://cdn.example.com/kitchen.jpg\""));
        }

        [Test]
        public void EmptyPromptFailsValidation()
        {
            var spec = new MovoaShotSpec { prompt = "   " };
            Assert.IsFalse(spec.TryValidate(out string err));
            Assert.IsNotEmpty(err);
        }

        [Test]
        public void OutOfRangeDurationFailsValidation()
        {
            var spec = new MovoaShotSpec { prompt = "Test shot", duration = 60 };
            Assert.IsFalse(spec.TryValidate(out string err));
            Assert.IsNotEmpty(err);
        }
    }
}
