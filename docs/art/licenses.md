# Player experience licenses

The client uses the project’s original champions, portraits, ability icons, arena, effects and audio cues. [The project license](../../LICENSE) applies to project code. This list covers the external creative inputs to the player journey.

| Input | Source and terms | Shipped material |
| --- | --- | --- |
| Cinzel | [Cinzel by the Cinzel Project Authors](https://github.com/google/fonts/tree/main/ofl/cinzel), SIL Open Font License 1.1 | Unmodified variable TTF, renamed file only. [License](../../client/Divine%20Eclipse/Assets/Journey/Fonts/cinzel-OFL.txt) |
| Lato | [Lato by Łukasz Dziedzic](https://github.com/google/fonts/tree/main/ofl/lato), SIL Open Font License 1.1 | Regular and Bold TTF. [License](../../client/Divine%20Eclipse/Assets/Journey/Fonts/lato-OFL.txt) |
| Browser transaction serializer | [Solana web3.js 1.99.0](https://www.npmjs.com/package/@solana/web3.js/v/1.99.0), MIT, Solana Labs | Pinned IIFE and license shipped as `TemplateData/solana-web3.js` and `TemplateData/solana-web3-LICENSE.txt`. Phantom is installed separately. |
| English narrator | [Kokoro 0.9.4](https://github.com/hexgrad/kokoro), [Kokoro-82M](https://huggingface.co/hexgrad/Kokoro-82M/tree/f3ff3571791e39611d31c381e3a41a3af07b4987) and [af_heart](https://huggingface.co/hexgrad/Kokoro-82M/blob/f3ff3571791e39611d31c381e3a41a3af07b4987/voices/af_heart.pt) under Apache 2.0 | Original English lines synthesized offline. [License](../../client/Divine%20Eclipse/Assets/Journey/Fonts/Kokoro-Apache.txt) |

The local Web build uses the same Cinzel typeface on its [activation page](../../client/Divine%20Eclipse/Assets/WebGLTemplates/Eclipse/index.html). The [build step](../../client/Divine%20Eclipse/Assets/Editor/Journey/WebPlayerText.cs) copies the font and its license into the player’s `TemplateData` directory.

The Credits screen includes the license texts and identifies the narrator as AI-generated. The client contains no voice cloning feature. Weights and Python dependencies stay in a local build cache. The [English table](../../client/Divine%20Eclipse/Assets/Resources/Journey/English.txt) is the narration script. [Synthesis and normalization](../../client/Tools/narrate.py) run locally. [Music and effects](../../client/Tools/journey_score.py) are generated with code. [Export](../../client/Tools/export_journey.py) mixes the captured cues with the same audio assets the game plays.

The authoring environment uses Python 3.11, PyTorch, Misaki and spaCy’s English small pipeline. These tools run during production only. The Unity project uses the Editor's Timeline package and the existing Unity packages under their respective package licenses.

The browser wallet integration embeds @metamask/multichain-api-client 0.12.0. Its ISC notice is preserved in Assets/Editor/Journey/MetaMaskClient.txt. The [Solana Unity SDK](https://github.com/magicblock-labs/Solana.Unity-SDK/tree/bd0d30f648ed2368c0775e8c2eecd578eb6e4999) is restored separately at the pinned revision with its MIT license and third-party notices. The installer verifies every file, restores four Unity import settings and omits the incompatible editor tracker and samples. Unity registry packages are installed through Package Manager.
