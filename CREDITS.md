# ClaudeNebula component credits

This repository hosts Windows builds, installer source, release documentation and artwork. Third-party components retain their own licences.

## Desktop and runtime

The desktop app uses [Tauri](https://tauri.app/), [React](https://react.dev/), [Lucide](https://lucide.dev/) and Microsoft Edge WebView2. The runtime includes [CPython](https://www.python.org/), [pywin32](https://github.com/mhammond/pywin32), [psutil](https://github.com/giampaolo/psutil), [cryptography](https://cryptography.io/) and [PyWinRT](https://github.com/pywinrt/pywinrt). Python licence files are included in the runtime under `.venv/Scripts`. Package notices and metadata are in `.venv/Lib/site-packages`.

## Media and machine learning

- [FFmpeg](https://ffmpeg.org/) via [imageio-ffmpeg](https://github.com/imageio/imageio-ffmpeg) and [PyAV](https://github.com/PyAV-Org/PyAV). [FFmpeg licensing](https://ffmpeg.org/legal.html) and [upstream source](https://ffmpeg.org/download.html).
- [OpenCV](https://opencv.org/), [Pillow](https://python-pillow.org/), [NumPy](https://numpy.org/), [PDFium bindings](https://github.com/pypdfium2-team/pypdfium2), [RapidOCR](https://github.com/RapidAI/RapidOCR), [ONNX Runtime](https://onnxruntime.ai/), [CTranslate2](https://github.com/OpenNMT/CTranslate2) and [SentencePiece](https://github.com/google/sentencepiece).
- The bundled FSRCNN upscaler comes from [Saafke/FSRCNN_Tensorflow](https://github.com/Saafke/FSRCNN_Tensorflow). See `native/assets/FSRCNN-LICENSE`.
- The bundled video sample is a muted, re-encoded four-second excerpt from [Big Buck Bunny](https://peach.blender.org/), © Blender Foundation 2008, Sunflower version by Janus Bager Kristensen 2013. [Source](https://download.blender.org/demo/movies/BBB/bbb_sunflower_2160p_60fps_normal.mp4.zip) · [Creative Commons Attribution 3.0](https://creativecommons.org/licenses/by/3.0/).
- Optional models are retrieved from [rembg](https://github.com/danielgatis/rembg/releases/tag/v0.0.0), [UVR MDX](https://github.com/TRvlvr/model_repo/releases/tag/all_public_uvr_models) and the [Argos Translate catalog](https://github.com/argosopentech/argospm-index).

The space goose and astronaut cat illustrations are AI-generated. Product names belong to their respective owners.
