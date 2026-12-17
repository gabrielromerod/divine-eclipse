# Player experience licenses

The client uses the project’s original champions, portraits, ability icons, arena, effects and audio cues. [The project license](../../LICENSE) applies to project code. This list covers the external creative inputs to the player journey.

| Input | Source and terms | Shipped material |
| --- | --- | --- |
| Cinzel | [Cinzel by the Cinzel Project Authors](https://github.com/google/fonts/tree/main/ofl/cinzel), SIL Open Font License 1.1 | Unmodified variable TTF, renamed file only. [License](../../client/Divine%20Eclipse/Assets/Journey/Fonts/cinzel-OFL.txt) |
| Lato | [Lato by Łukasz Dziedzic](https://github.com/google/fonts/tree/main/ofl/lato), SIL Open Font License 1.1 | Regular and Bold TTF. [License](../../client/Divine%20Eclipse/Assets/Journey/Fonts/lato-OFL.txt) |
| English narrator | [Kokoro 0.9.4](https://github.com/hexgrad/kokoro), [Kokoro-82M](https://huggingface.co/hexgrad/Kokoro-82M/tree/f3ff3571791e39611d31c381e3a41a3af07b4987) and [af_heart](https://huggingface.co/hexgrad/Kokoro-82M/blob/f3ff3571791e39611d31c381e3a41a3af07b4987/voices/af_heart.pt) under Apache 2.0 | Original English lines synthesized offline. [License](../../client/Divine%20Eclipse/Assets/Journey/Fonts/Kokoro-Apache.txt) |

Credits includes the license texts and identifies the narrator as AI-generated. The client contains no voice cloning feature. Weights and Python dependencies stay in a local build cache. The English text table is the narration script.

The authoring environment uses Python 3.11, PyTorch, Misaki and spaCy’s English small pipeline. These tools run during production only. The Unity project uses the Editor's Timeline package and the existing Unity packages under their respective package licenses.
