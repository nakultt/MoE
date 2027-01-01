# MoE Model Manager

Native WinUI 3 desktop control center for local Inkling 2 Mini, Gemma 4, Qwen4, Qwen3.6, Nemotron 3 Nano Omni, LFM2.5, Qwen3.5, Nemotron 3 Nano, Qwen3, FLUX.3 Image Klein, FLUX.2 Klein, FastWan2.2, NVIDIA Parakeet, and Kokoro models. It provides multimodal Markdown chat, image/video generation, speech transcription, text-to-speech playback, and an OpenAI-compatible API.

## What is included

- Windows 11 Fluent interface: navigation pane (Chat, Images, Video, Audio, Models, API & activity, Settings), Mica backdrop, light/dark/high-contrast themes, and publisher logos for every model.
- Model selection, load, eject, and live runtime status, with a **Models** page that lists every runtime, its files, and any load error.
- Streaming local chat with native Markdown rendering and image, audio, or video attachments. Most chat models can switch reasoning on or off per request with a thinking-token budget, a context-window ring shows how much of the window the conversation has consumed, and **New chat** clears prior context without ejecting the model.
- Saved chat history on this PC: reopen, rename, delete, or export conversations as Markdown, and turn saving off or clear all history in **Settings**.
- FLUX.3 Image Klein (default) and FLUX.2 Klein image generation with a model picker, size selection, in-app preview, automatic local saving, and cancel support.
- FastWan2.2 three-step video generation with Turbo, Balanced, and Quality presets, in-app MP4 playback, local saving, and stop/eject support.
- Native C# speech-to-text with Parakeet TDT 0.6B v3 INT8 and text-to-speech with Kokoro 82M, including editable transcription, voice/speed selection, WAV playback, and local saving.
- OpenAI-compatible `GET`/`POST`/`DELETE` proxy at `http://127.0.0.1:8081/v1`.
- Headless mode (`moe-manager --headless`) and a localhost-only control API (`/moe/models`, `/moe/load`, `/moe/eject`, `/moe/shutdown`) so scripts and coding agents can start the app and load models without the window.
- Request activity showing chat TPS, image duration, or completed video generation duration for desktop and external API calls.
- Pinned llama.cpp runtime installer (`b12651`, CUDA 12.4) with Inkling 2 Mini looped-layer support and Nemotron Omni image, audio, and video input support, plus a second "next" runtime (`b12973`) for Qwen4.
- Pinned official CUDA 12 stable-diffusion.cpp image runtime (`master-1117-0d71f96`) with native CUDA SageAttention.
- Pinned FastVideo WSL runtime (`1b2b2a0`) with FP8 transformer quantization and layerwise offload.
- In-process sherpa-onnx 2.0.3 audio runtime; Python and a separate audio server are not required.
- Reproducible x64 MSIX packaging script.

The GGUF and safetensors files are intentionally not stored in this repository. The app and runtimes live in the repository, while large model files stay under `E:\Models`.

---

## Environment Setup & Reproduction Guide

Follow these steps to set up a fresh clone into a fully operational local AI control center.

### Prerequisites

| Requirement | Specification |
| --- | --- |
| **Operating System** | Windows 11 x64 |
| **GPU** | NVIDIA RTX GPU with CUDA driver installed (8 GB VRAM minimum, RTX 4060 verified) |
| **System RAM** | 32 GB minimum (64 GB host RAM recommended for sustained FastWan video generation) |
| **SDK & Workload** | [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) + Windows application development workload |
| **Build Tools** | [Git](https://git-scm.com/), [CMake](https://cmake.org/), NVIDIA CUDA Toolkit (12.x and 13.x) |
| **WSL Support** | WSL 2 with Ubuntu (required for FastVideo video runtime) |
| **Python Tooling** | `uv` and Hugging Face CLI (`uv tool install huggingface-hub`) |

---

### Step-by-Step Setup

#### 1. Clone the repository

```powershell
git clone https://github.com/nakultt/MoE.git
Set-Location MoE
```

#### 2. Verify & Configure WSL 2 Environment (for FastVideo Video Generation)

FastVideo runs inside WSL 2 (Ubuntu) and requires sufficient RAM allocation (`28GB` recommended) and matching username configuration:

```powershell
# Run WSL diagnostic, auto-configure %USERPROFILE%\.wslconfig memory limits, and sync video-model.json to your WSL username
.\scripts\verify-wsl-environment.ps1 -ConfigureWslConfig

# If .wslconfig was created or updated, restart WSL for changes to take effect:
wsl --shutdown
```

#### 3. Install local inference runtimes

Run the runtime installation scripts to download and compile native backends:

```powershell
# Install llama.cpp release b12651 with CUDA 12.4 into runtime\llama.cpp (version set in settings.ps1)
.\scripts\install-runtime.ps1
# Install the newer b12973 build that Qwen4 needs into runtime\llama.cpp-next
.\scripts\install-runtime.ps1 -Next

# Download the pinned stable-diffusion.cpp CUDA 12 build (master-1117-0d71f96) into runtime\stable-diffusion.cpp
.\scripts\install-image-runtime.ps1
```

#### 4. Download model weights

Run the automated Hugging Face setup scripts to download model weights into `E:\Models` or another model directory:

```powershell
# Download Qwen4 35B A3B, Qwen3.6 35B A3B, Gemma 4 26B A4B, Inkling 2 Mini GGUFs, vision projectors, MTP draft models,
# and the small LFM2.5, Qwen3.5 and Nemotron 3 Nano 4B models (~112 GB)
.\scripts\setup-llm-models.ps1 -ModelRoot 'E:\Models'

# Download the low-memory GGUF and build the combined NVIDIA vision+audio projector (~22 GB total download)
.\scripts\setup-nemotron-omni.ps1

# Download FLUX.3 Image Klein Q4_K GGUF, Qwen3-VL 4B text encoder, and FLUX.2 VAE (~6.3 GB)
.\scripts\install-image-model.ps1 -ModelDirectory 'E:\Models\flux3-klein'

# Setup FastVideo WSL environment, apply 8 GB VRAM patch, and download FastWan2.2 5B video model (~24 GB)
.\scripts\setup-video-runtime.ps1 -ModelDirectory 'E:\Models\fastwan2.2-5b'

# Download Parakeet TDT 0.6B v3 STT & Kokoro 82M TTS ONNX model archives (~800 MB)
.\scripts\setup-audio-models.ps1 -ModelRoot 'E:\Models'
```

#### 5. Configure local model paths

If your models are stored outside the default directory, update the paths in the JSON configuration files under `src\MoE.ModelManager\Configuration\`:

- **Text models:** [models.json](src/MoE.ModelManager/Configuration/models.json) (`modelPath`, `visionProjectorPath`, `draftModelPath`)
- **Image model:** [image-models.json](src/MoE.ModelManager/Configuration/image-models.json) (`diffusionModelPath`, `textEncoderPath`, `vaePath`)
- **Video model:** [video-model.json](src/MoE.ModelManager/Configuration/video-model.json) (`modelPath`)
- **Audio models:** [audio-model.json](src/MoE.ModelManager/Configuration/audio-model.json) (`parakeetModelPath`, `kokoroModelPath`)

Also verify path settings in `settings.ps1` if using fallback llama.cpp Web UI launcher scripts.

#### 6. Build and run the desktop application

```powershell
# Build and run Debug build
dotnet build .\src\MoE.ModelManager\MoE.ModelManager.csproj -c Debug -p:Platform=x64
dotnet run --project .\src\MoE.ModelManager\MoE.ModelManager.csproj -c Debug -p:Platform=x64
```

#### Run headless (no window)

The MSIX registers the `moe-manager` execution alias. Headless mode starts only the API; load models through the [control API](#model-control-api-localhost-only).

```powershell
moe-manager --headless
```

Only one instance runs. Launching the app again (Start menu or `moe-manager`) while it runs headless opens the window in that same instance, already showing any loaded models. Closing the window, or `POST /moe/shutdown`, ejects every model and exits.

#### 7. Run test suite

```powershell
dotnet test .\src\MoE.ModelManager.Tests\MoE.ModelManager.Tests.csproj -c Debug -p:Platform=x64
```

#### 8. Build MSIX installer (optional)


```powershell
# Generate self-signed certificate and build x64 MSIX package
.\scripts\build-installer.ps1

# Install locally via App Installer
.\scripts\install-app.ps1
```

Commits pushed to `main` that change the WinUI project, its tests, installer/runtime scripts, or the release workflow automatically run [release-app.yml](.github/workflows/release-app.yml). The workflow restores the pinned native runtimes, builds and tests the app, signs a uniquely versioned x64 MSIX, calculates SHA-256 checksums, and publishes the MSIX, public certificate, and checksum file to a GitHub Release. The private signing key is stored only in the `MOE_SIGNING_CERTIFICATE_PFX` repository secret; its password is stored in `MOE_SIGNING_CERTIFICATE_PASSWORD`.

---

### Local speech configuration


The Audio page exposes Parakeet and Kokoro as independent CPU runtimes, each with its own load and eject controls. Parakeet handles multilingual transcription and token timestamps; Kokoro provides the configured American and British English voices. Load only the capability you need, or keep both loaded. Because they run through native ONNX in the WinUI process, they use no meaningful GPU memory and can remain loaded while a text, image, or video model uses the RTX 4060.

The verified smoke test generated 3.59 seconds of Kokoro speech and Parakeet transcribed the result exactly in 0.29 seconds. Run `scripts\setup-audio-models.ps1` once to download the approximately 800 MB compressed model archives; extracted models remain outside the repository.

### FastWan2.2 video configuration

The video model is `FastVideo/FastWan2.2-TI2V-5B-FullAttn-Diffusers`. The 24.2 GB repository remains on disk and is not copied into the MSIX. FastVideo runs inside Ubuntu WSL and uses FP8 transformer quantization plus layerwise CPU-to-GPU offload so the active layer and working tensors fit the 8 GB RTX 4060. Text encoder and VAE components are offloaded between stages.

The app provides three initial presets. A complete Turbo API smoke test on the RTX 4060 8 GB produced a valid H.264 MP4 at 384×384, 25 frames, 12 FPS, and 2.083 seconds. Model initialization took about 7 minutes 25 seconds and generation took 458.15 seconds (7 minutes 38 seconds). The measured VRAM high-water mark from `nvidia-smi` was approximately 7.62 GB.

This configuration is capacity-oriented, not real-time. During the verified run, WSL used about 23 GB RAM and 3.2 GB swap while Windows had only 0.10 GB free. Expect heavy SSD paging on a 32 GB machine; 64 GB system RAM is recommended for sustained video work. Eject the video runtime after generation to release RAM and swap pressure.

The pinned FastVideo checkout receives [an 8 GB compatibility patch](patches/fastvideo-8gb-vram.patch) during setup. It prevents the CPU-offloaded UMT5 root wrapper from briefly materializing the full encoder on CUDA and moves decoded media to CPU before multiprocessing transport, avoiding a second CUDA allocation after generation.

| Preset | Native output | Denoising steps |
| --- | --- | ---: |
| Turbo | 384×384, 25 frames at 12 FPS | 3 |
| **Balanced (default)** | **448×448, 49 frames at 16 FPS** | **3** |
| Quality | 512×512, 81 frames at 16 FPS | 3 |

## Measured configurations on this machine

| Model | Context | KV cache | CPU MoE layers | Speculative decoding | Sustained result |
| --- | ---: | --- | ---: | --- | ---: |
| Qwen4 35B A3B UD-Q4_K_XL (runtime b12973) | 131,072 | Q4 | 36 | Off (built-in MTP measured slower) | 29.6 TPS |
| Qwen3.6 35B A3B Q4_K_M | 8,192 | F16 | 30 | Off | 41.18 TPS |
| Gemma 4 26B A4B QAT UD-Q4_K_XL | 65,536 | Q4 | 20 | Q8 MTP, draft length 2 | 50.54 TPS |
| Nemotron 3 Nano Omni 30B A3B APEX-I-Nano | 8,192 | Q8 | 40 | Off (no compatible draft tensors) | 38.83 TPS |
| Inkling 2 Mini 26.4B UD-Q4_K_XL | 32,768 | Q8 | 17 of 24 (`-ot`, loop core 6–12 on GPU) | Off (DSpark measured slower) | 19.30 TPS |
| LFM2.5 8B A1B Q4_K_M | 32,768 | F16 | 0 | Off | 140.18 TPS |
| Qwen3 4B Q4_K_M | 32,768 | Q8 | 0 (dense) | Off | 61.67 TPS |
| Qwen3-VL 4B Instruct Q4_K_M (text only) | 32,768 | Q8 | 0 (dense) | Off | 59.92 TPS |
| Nemotron 3 Nano 4B Q8_0 | 32,768 | Q8 | 0 (dense) | Off | 44.7 TPS (chat requests) |
| Qwen3.5 4B Q8_0 | 32,768 | Q8 | 0 (dense) | Off | 36.77 TPS |
| Qwen3.5 9B Q4_K_M | 32,768 | Q8 | 0 (dense) | Off | 31.06 TPS |

Gemma is one main model. Its small Q8 MTP GGUF is a speculative-decoding helper, not a second chat model. Both files are loaded together when Gemma is selected.

The last six models fit fully in 8 GB of VRAM, so no experts run on the CPU. Qwen3 4B and Qwen3-VL 4B are the FLUX.2 and FLUX.3 text encoder files, listed as chat models without a second download. `benchmark-model.ps1` sends a raw prompt, which Nemotron 3 Nano 4B answers with an immediate end token (0 TPS), so its speed was measured through `/v1/chat/completions`.

Short replies can report lower TPS because startup/prompt overhead dominates. Longer generations are the useful performance measurement.

### Image model performance

Two image models are configured in `Configuration/image-models.json`; the first is the default and the Images page has a picker.

- **FLUX.3 Image Klein (default):** 5.6B distilled transformer (Q4_K), Qwen3-VL 4B text encoder (Q4_K_M), FLUX.2 VAE, 16 steps. Best quality.
- **FLUX.2 Klein 4B:** 4B distilled transformer (Q4_0), Qwen3 4B text encoder, four steps. Fastest.

Everything runs on CUDA, including the VAE, with diffusion flash attention and direct VAE convolution. Native CUDA SageAttention (`--sage-attn`) is a per-model `extraArguments` flag: it speeds up FLUX.2 by about 30% but makes FLUX.3 slightly slower, so only FLUX.2 enables it. Re-run with `benchmarks\benchmark-flux.ps1 -ModelId <id> -Size 768x768`.

Warm generation time on the RTX 4060 Laptop GPU (8 GB), stable-diffusion.cpp `master-1117-0d71f96`:

| Model | 512×512 (default) | 768×768 | Peak VRAM |
| --- | ---: | ---: | ---: |
| **FLUX.3 Image Klein** (16 steps) | **5.57 s** | **15.20 s** | ~5.9 GB |
| FLUX.3 Image Klein + `--sage-attn` | 6.05 s | 15.31 s | ~5.0 GB |
| **FLUX.2 Klein 4B** + `--sage-attn` (4 steps) | **1.92 s** | **4.55 s** | ~5.2 GB |

Upgrading stable-diffusion.cpp from `e31a86c` to `master-1117-0d71f96` (November 2026) cut FLUX.2 from 11.28 s to 3.13 s at 512×512 and from 33.79 s to 6.04 s at 768×768 before SageAttention.

The official FP8 transformer was tested first but took several minutes at 512×512 in this C++ backend. The Q4 checkpoint produced good visual quality and was substantially faster. Only one LLM or image model is held on the GPU at a time; loading a FLUX model ejects the LLM, and loading an LLM ejects FLUX.

### Qwen embedded-MTP comparison

Qwen's main GGUF contains an embedded MTP head, so it does not need a separate draft GGUF. On this 8 GB RTX 4060 configuration, however, embedded MTP is slower because drafting repeats CPU-offloaded expert work. The app and fallback launcher therefore keep MTP disabled for Qwen.

The end-to-end comparison used a 16,384-token context, 30 CPU MoE layers, a deterministic long-form prompt, and three 512-token generations per configuration:

| Qwen MTP draft length | Median generation speed |
| ---: | ---: |
| Off | 27.40 TPS |
| 1 | 9.48 TPS |
| 2 | 10.57 TPS |
| 3 | 10.71 TPS |
| 4 | 9.95 TPS |

That MTP comparison used the original 16K context, Q8 KV cache, and 16-thread configuration. Direct-decoding tuning subsequently raised Qwen to 41.18 TPS with an 8K context, F16 KV cache, 14 P-core threads, 30 CPU MoE layers, and MTP disabled. Re-run a configuration with `benchmarks\benchmark-qwen3.6-config.ps1`; draft length `0` remains the verified winner.

| Qwen direct-decoding configuration | Median generation speed |
| --- | ---: |
| 16K, Q8 KV, 16 threads | 27.40 TPS |
| 8K, Q8 KV, 16 threads | 35.78 TPS |
| 8K, Q4 KV, 14 threads | 36.92 TPS |
| **8K, F16 KV, 14 threads** | **41.18 TPS** |

The winning Balanced-power samples were 37.78, 41.73, and 41.18 TPS. The first generation after loading is colder; sustained requests exceed 40 TPS. Ultimate Performance produced a similar 40.01 TPS median, so the app does not change the Windows power plan.

### Gemma MTP and CPU-offload comparison

Gemma was reverified with the same deterministic long-form prompt and three 512-token generations for the competitive configurations. Q8 MTP with two draft tokens remains the fastest option:

| Gemma draft configuration | CPU MoE layers | Median generation speed |
| --- | ---: | ---: |
| None | 20 | 31.27 TPS |
| Q4 MTP, length 2 | 20 | 48.95 TPS |
| Q8 MTP, length 1 | 20 | 42.34 TPS |
| **Q8 MTP, length 2** | **20** | **51.51 TPS** |
| Q8 MTP, length 3 | 20 | 38.56 TPS |
| Q8 MTP, length 4 | 20 | 34.23 TPS |

The winning Q8 length-2 configuration was also screened with 18–22 CPU MoE layers. Twenty layers remained fastest; moving in either direction reduced TPS or left too little VRAM headroom. Re-run an individual combination with `benchmarks\benchmark-gemma-config.ps1 -CpuMoeLayers <0-30> -Draft <none|q4|q8> -DraftTokens <1-8> -Context <2048-65536> -CacheType <f16|q8_0|q4_0>`.

#### Gemma context window

The draft-length table above used the original 8K/Q8-KV profile. Gemma's context was subsequently raised to 65,536 tokens with a Q4 KV cache, which is the shipped default.

Gemma 4 interleaves five sliding-window attention layers (1,024-token window) with one global-attention layer, and the five global layers use only two KV heads. The per-token KV cost is therefore small and largely independent of context length, so 8K to 64K costs roughly 660 MiB of VRAM and no measurable throughput.

| Gemma context configuration | Median generation speed | GPU memory |
| --- | ---: | ---: |
| 8K, Q8 KV (previous default) | 49.46 TPS | 6,900 MiB |
| **64K, Q4 KV (current default)** | **50.54 TPS** | **7,564 MiB** |

Both rows were measured with `-UltimatePerformance`, three 512-token generations, 20 CPU MoE layers, and Q8 MTP at draft length 2. The two medians are within run-to-run spread, so the larger window is effectively free rather than faster.

The ceiling is 65,536 and it is not a VRAM limit. Above that the Q8 MTP drafter fails to load with `invalid vector subscript`, at Q4 KV as well as Q8, because 64K is the drafter's own window. Dropping the drafter allows 131,072 tokens but costs roughly 20% throughput, so the app keeps MTP and stops at 64K.

Q4 KV quantizes the K cache as well as the V cache, so long-context recall may degrade relative to the previous Q8 profile. Throughput was also measured with a near-empty cache; a genuinely full 64K window is slower.

---

### llama.cpp runtime: b12651 with CUDA 12.4

Inkling 2 Mini needs llama.cpp b12611 or newer (`inkling2_loop`), so the bundled runtime moved from b10359 to b12651 (November 2026). Every flag the app passes was rechecked. On the same b12651 build, the CUDA 12.4 binaries decoded Gemma about 20% faster than the CUDA 13.5 binaries on this RTX 4060 Laptop GPU, so the app ships CUDA 12.4:

| Gemma 4 26B A4B, same settings | Runs (median TPS) |
| --- | --- |
| b10359 + CUDA 12.4 (previous) | 47.73, 44.56 |
| b12651 + CUDA 13.5 | 45.96, 42.96, 47.82, 40.58, 43.47 |
| **b12651 + CUDA 12.4 (shipped)** | **64.11, 51.37, 51.88** |

Absolute numbers drift with laptop temperature; runtimes were alternated back to back. Change the build or CUDA version in `settings.ps1` and add its hashes to `scripts\install-runtime.ps1`; `install-runtime.ps1 -Destination runtime\llama.cpp-test -Cuda 13.5` installs a second copy for A/B tests with `benchmarks\benchmark-model.ps1 -RuntimeDir`.

### Qwen4 35B A3B and the second llama.cpp runtime

[Qwen4 35B A3B](https://huggingface.co/Qwen/Qwen4-35B-A3B) (December 2026) is a 40-layer MoE (256 experts, 8 routed + 1 shared, 3B active) that interleaves 30 Gated DeltaNet layers with 10 Qwen Sparse Attention layers, plus a 20B-parameter n-gram embedding table ("engram") read at layer 2. The app uses Unsloth's [`UD-Q4_K_XL`](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/tree/main/UD-Q4_K_XL): the first file (24.7 GB) holds the network and a built-in MTP head, the second (11.5 GB) holds only the n-gram table.

**Runtime.** Qwen4 needs llama.cpp PR #33626 (b12969 or newer). b12973 cut Gemma 4's MTP draft acceptance from 0.997 to 0.659 (55.5 to 44.4 TPS, back to back; without the drafter both builds ran Gemma at 41–42 TPS, and Qwen3.6, Inkling and Nemotron were unchanged). So the app ships two builds: `Runtime` (b12651) for every existing model and `RuntimeNext` (b12973) for models with `"runtime": "next"` in `models.json`. `RuntimeNext` ships only `llama-server` and its libraries and loads the CUDA runtime DLLs from `Runtime` through `PATH`.

**Memory.** Only the 10 sparse-attention layers keep a KV cache (2 KV heads), so 32K context costs 340 MiB at Q8 plus an 85 MiB indexer cache, and 128K fits at Q4. The n-gram table stays memory-mapped on the SSD (`--load-mode mmap --lazy-mode on -ot per_layer_token_embd=CPU`): each token reads a few 128-value rows, and Windows keeps hot rows in the page cache. The first generation after a load runs about 20–25% slower while those rows come in.

Tuning findings on 8 GB VRAM + 32 GB RAM (32K context unless noted; absolute numbers drift ±15% with other load on the PC, so compare rows measured together):

| Qwen4 configuration | Median TPS | VRAM |
| --- | ---: | ---: |
| `-ncmoe 33` | 30.65 (overflows VRAM) | 7,830 MiB |
| `-ncmoe 34` | 30.8 (36.2 best run) | 7,656 MiB |
| **`-ncmoe 36`** | **34.62** | 6,491 MiB |
| `-ncmoe 38` | 32.74 | 5,367 MiB |
| `-ncmoe 40` | 30.63 | 4,244 MiB |
| `-ncmoe 40` + `--moe-cache-mib 2500–3000` (GPU expert cache) | 20.2–20.5 | 6.4–6.9 GiB |
| `-ncmoe 37` + built-in MTP, draft 1 / 2 / 3 | 33.8 / 30.2 / 26.1 (acceptance ~0.40) | 6.5 GiB |
| `--load-mode none --no-host` (CPU weight repacking) | 27.73 vs 29.93 mmap | 6.1 GiB |
| 8 P-core threads (`-C 0x5555`) / 20 threads with E-cores | 29.63 / 21.42 vs 25.84 at 16 | |
| **Shipped: `-ncmoe 36`, 128K context, Q4 KV, 16 threads, vision** | **29.6** (5 runs) | 6,991 MiB |

- The GPU expert cache (`--moe-cache-mib`, in mainline since November 2026) was slower at every size: uploading experts over the laptop's PCIe costs more than computing them on the CPU.
- The built-in MTP head works with `--spec-type draft-mtp` and no separate draft file, but every drafted token is verified through CPU-resident experts, so it stays off.
- `--load-mode none` without `--no-host` puts the CPU experts in ~12 GB of pinned memory (shown as shared GPU memory) and fails with `CUDA error: shared object initialization failed`.

### Inkling 2 Mini 26.4B

[Thinking Machines Inkling 2 Mini](https://huggingface.co/thinkingmachines/Inkling-2-Mini) is a looped MoE: 24 layers with 128 experts (8 active), where layers 6–17 run three times per token, so every token takes 48 layer passes. The app uses Unsloth's mainline-layout [`UD-Q4_K_XL`](https://huggingface.co/unsloth/Inkling-2-Mini-GGUF/tree/main/Mainline_Support) (17.6 GB) and the F16 vision projector.

Tuning findings on 8 GB VRAM + 32 GB RAM:

- `-ncmoe` does not move Inkling's fused `ffn_gate_up_exps` tensors (9.8 GB), so they overflowed into shared GPU memory. The catalog uses an explicit `-ot` override instead (`extraArguments` in `models.json`).
- The default 512-token micro-batch reserved a 9.9 GB CUDA compute buffer. `-ub 128 --no-op-offload` cuts it to 0.84 GB.
- The freed VRAM holds the experts of loop-core layers 6–12 (each runs three times per token); all other experts stay in system RAM.
- 16 threads is fastest (12: 17.9, 8: 14.7, 20: 11.2 TPS).
- The DSpark drafter needs the unmerged llama.cpp PR #32218 and does not load in b12651. A local build of that PR (CUDA 13.4) decoded 18.0 TPS without the drafter and 11.9 / 10.3 / 9.2 TPS with 2 / 3 / 4 draft tokens, because every drafted token is verified through CPU-resident experts, so DSpark stays off.
- Measured with other apps closed (about 20 GB of RAM free). With RAM nearly full, Windows evicts the memory-mapped CPU experts and TPS drops; loading the whole model into RAM (`-lm none`) gave no gain (19.24 TPS).

| Inkling configuration | Median TPS |
| --- | ---: |
| `-ncmoe 24` (experts overflow VRAM) | 12.06 |
| `-ot` all experts on CPU, `-ub 128 --no-op-offload` | 12.85 |
| + loop-core 6–11 on GPU | 17.32 |
| **+ loop-core 6–12 on GPU (shipped)** | **19.30** |
| + loop-core 6–13 on GPU (VRAM full) | 17.32 |

Inkling is slower than Gemma here because each token needs 48 layer passes and about 27 of them still use CPU-resident experts; even an A100 40 GB with the whole model on the GPU decodes it at about 46 TPS without DSpark. Gemma stays the default chat model. Inkling's template ignores `enable_thinking` and reads `reasoning_effort`, so a non-thinking request also gets `reasoning_effort: "none"` (see `ThinkingModeDefaults.cs`). At effort zero Inkling still writes a short plan. A zero `reasoning_budget_tokens` must not be forced: Inkling then loops on empty thinking blocks until the token limit.

### Nemotron 3 Nano Omni 30B A3B

[NVIDIA Nemotron 3 Nano Omni 30B A3B Reasoning](https://huggingface.co/nvidia/Nemotron-3-Nano-Omni-30B-A3B-Reasoning-BF16) is the app's general media-understanding model. It accepts text, images, audio, and video and produces text. It does not generate image, audio, or video files; FLUX.3, Kokoro, and FastWan remain the dedicated generation backends.

The configured [`APEX-I-Nano` GGUF](https://huggingface.co/mudler/Nemotron-3-Nano-Omni-30B-A3B-Reasoning-APEX-GGUF) is a community low-memory quant derived from NVIDIA's official reasoning checkpoint. Its 16.77 GiB model plus 2.783 GiB CPU-resident multimodal projector can run with expert offload on this machine's 8 GB RTX 4060 and 32 GB system RAM. The projector is rebuilt locally from NVIDIA's official BF16 media shard and contains both CRADIO vision and Parakeet audio encoders; the community repository's supplied 1.48 GiB projector contains vision tensors only despite its model-card description. NVIDIA's official FP8/NVFP4 deployment requires substantially more VRAM and is not used by this configuration. The optimized profile keeps the first 40 layers' MoE weights on CPU, moves later expert weights to the GPU, uses an 8,192-token context and Q8 KV cache, and leaves the projector in system RAM.

This is not NVIDIA's reference/native-video deployment. NVIDIA specifies at least an RTX 5090 32 GB for the official 21 GB NVFP4 checkpoint, 48 GB for FP8, or an H100 80 GB for BF16. The reference vLLM pipeline samples video at up to 1–2 FPS / 128–256 frames and can process embedded audio. On the 8 GB/32 GB profile, the desktop app uniformly samples four 384×384 frames across the complete clip and submits them through CRADIO as an ordered image sequence, while the first embedded audio track is submitted separately through Parakeet. This avoids llama.cpp's long-video context/RAM failure while preserving local video+speech Q&A, but temporal accuracy may differ from the official vLLM/TensorRT pipeline.

Use the **Think** menu in the Chat message box. Turning it off sends `chat_template_kwargs.enable_thinking=false`; turning it on sends `true`. The switch applies to every reasoning model except LFM2.5, which always reasons. The same field is available to external API clients. Attach one supported file per desktop message:

| Input | Desktop limit | Formats |
| --- | ---: | --- |
| Image | 20 MB | PNG, JPEG, WebP, BMP, GIF |
| Audio | 64 MB | WAV, MP3, FLAC |
| Video | 180 MB | MP4, MKV, WebM, MOV, AVI |

For a video with an audio track, the desktop app automatically extracts the first track as 16 kHz mono WAV and submits it after four uniformly sampled JPEG frames and before the text question. The packaged runtime uses `ffmpeg` and `ffprobe`; install FFmpeg and ensure both executables are available on `PATH`. The verified 28.5-second starship clip used 1,054 prompt tokens and returned a correct visible launch description at 40.73 TPS. Native `input_video` remains available to external API clients, but on this 8K/32 GB configuration long clips should likewise be converted to a small ordered `image_url` sequence plus `input_audio`.

For direct llama.cpp use without the desktop app:

```powershell
.\scripts\start-nemotron-omni.ps1
```

---

## Local model quality test

A hard, auto-graded 31-item test (November 2026) compared the main chat models through the app API with thinking off (Qwen4 added December 2026): 7 math, 7 logic, 5 coding tasks run against unit tests, 4 strict instruction-following tasks and 8 tool-calling scenarios (tool choice, no-tool restraint, parallel calls, nested and typed arguments, answering from a tool result).

![Hard test score vs average seconds per question](docs/images/local-llm-hard-test.png)

| Model | Math | Logic | Coding | Instructions | Tools | Total | Avg s / question |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| **Gemma 4 26B A4B** | 7/7 | 7/7 | 4/5 | 4/4 | 8/8 | **30/31** | **7.4** |
| Inkling 2 Mini 26.4B | 7/7 | 7/7 | 4/5 | 4/4 | 8/8 | **30/31** | 25.9 |
| Qwen4 35B A3B | 7/7 | 7/7 | 4/5 | 3/4 | 8/8 | 29/31 | 9.9 |
| Qwen3.6 35B A3B | 7/7 | 7/7 | 5/5 | 3/4 | 7/8 | 29/31 | 11.4 |

Gemma matches Inkling's accuracy at 3.5x the speed, so it stays the default. Qwen3.6 invented a stock price instead of calling the stock tool. Qwen4 fixes that and passes every tool test, but misses one coding task (longest palindrome) and one strict instruction (the acrostic).

## Reasoning and context use

Every chat model except Qwen3-VL 4B exposes a thinking channel, so `supportsReasoning` is set for them in `Configuration/models.json` and the **Think** menu is live. LFM2.5 ignores `enable_thinking`: its template has no switch, so it reasons before every answer even with thinking off.

### Every request defaults to non-thinking

The model templates disagree about their own default: Qwen3.6 and Nemotron Omni think unless told otherwise, while Gemma 4 defaults to a direct answer. To make behaviour uniform, `OpenAiProxyService` injects `chat_template_kwargs.enable_thinking=false` into any `/v1/chat/completions` request that does not set the field. An explicit `true` or `false` from a client is always honoured, so opting in stays a one-field change.

Inkling 2 reads `reasoning_effort` instead, so a non-thinking request also gets the model's `thinkingOffReasoningEffort` from `models.json` (`"none"`, also set for Gemma, Qwen3.6 and Nemotron to keep their earlier behaviour). Qwen4 has none: its template accepts only `xhigh`, `high`, `low` and `off`, answers `"none"` with HTTP 500, and rejects `off` combined with `enable_thinking=true`, so it gets `enable_thinking=false` alone.

The desktop **Reasoning** switch in the **Think** menu is also off by default.

### Thinking budget

`llama-server` is started with `-rea auto` for reasoning-capable models so the template, and therefore the per-request `enable_thinking` field, decides whether thoughts are produced. Thoughts are returned in `message.reasoning_content` and are rendered in a collapsed **Thinking** expander in the desktop chat rather than mixed into the answer.

An unbounded thinking channel can consume the entire token limit and return empty visible content. The **Think** menu in the Chat message box therefore exposes a thinking-budget slider (0 to 4,096 tokens, default 512) that sends `reasoning_budget_tokens`. Measured on Gemma at a 400-token limit:

| Request | Reasoning characters | Answer characters |
| --- | ---: | ---: |
| `enable_thinking=false` | 0 | 1,323 |
| `enable_thinking=true`, no budget | 1,131 | **0** |
| `enable_thinking=true`, budget 64 | 156 | 1,137 |

Setting the slider to 0 sends no budget and lets the model think without limit.

### Context window ring

The Chat message box shows a progress ring and a `used / limit` caption for the loaded model's context window (hover it for the percentage). The counts come from the `usage` object in the final streaming chunk, which the proxy already requests through `stream_options.include_usage`, so the ring reflects the tokens the backend actually charged rather than a client-side estimate. It resets on **New chat** and when the selected model changes.

### Chat history

Each conversation is saved after every reply as one JSON file in `%LOCALAPPDATA%\MoEModelManager\Chats`. Only text, reasoning, and attachment file names are stored; attached media is never copied. The **History** pane in Chat reopens, renames, exports (Markdown), and deletes conversations. **Settings → Chat history** turns saving off, opens the folder, or deletes everything. A reopened conversation can be continued with any loaded model, but earlier attachments are not resent.

---

## API Documentation

This section provides complete, production-ready documentation of the OpenAI-compatible loopback API. The API is designed so that **external projects can consume it identically to the OpenAI API** for local AI generation across text, image, video, and audio modalities.

### Connection details

| Property | Value |
| --- | --- |
| **Base URL** | `http://127.0.0.1:8081/v1` |
| **Protocol** | HTTP/1.1; loopback by default, optional unauthenticated LAN binding in the app |
| **Authentication** | None required (pass `api_key="local"` for OpenAI SDK compatibility) |
| **CORS** | Fully open (`*`), all methods |
| **Max request body** | 256 MB (`268,435,456` bytes) |
| **Source header** | Optional `X-MoE-Client: desktop` to label requests as originating from the built-in UI |

### Model identifiers

| Model ID | Type | Runtime | Description |
| --- | --- | --- | --- |
| `inkling-2-mini` | Text (LLM) | llama.cpp (CUDA) | Inkling 2 Mini 26.4B looped MoE (3.4B active), UD-Q4_K_XL, 32K context, 19.3 TPS, vision-capable |
| `gemma-4-26b-a4b` | Text (LLM) | llama.cpp (CUDA) | Gemma 4 26B A4B, QAT UD-Q4_K_XL with Q8 MTP, 64K context, 50.54 TPS, vision-capable (default) |
| `qwen4-35b-a3b` | Text (LLM) | llama.cpp b12973 (CUDA) | Qwen4 35B A3B, UD-Q4_K_XL, 128K context, 29.6 TPS, vision-capable |
| `qwen3.6-35b-a3b` | Text (LLM) | llama.cpp (CUDA) | Qwen3.6 35B A3B, Q4_K_M, 41.18 TPS, vision-capable |
| `nemotron-3-nano-omni-30b-a3b` | Text output, omni input | llama.cpp (CUDA/CPU) | Nemotron 3 Nano Omni community GGUF; text, image, audio, and video understanding with optional reasoning |
| `lfm2.5-8b-a1b` | Text (LLM) | llama.cpp (CUDA) | LFM2.5 8B A1B, Q4_K_M, 32K context, 140 TPS (fastest), always reasons |
| `qwen3-4b` | Text (LLM) | llama.cpp (CUDA) | Qwen3 4B, Q4_K_M, 32K context, 62 TPS |
| `qwen3-vl-4b` | Text (LLM) | llama.cpp (CUDA) | Qwen3-VL 4B Instruct, Q4_K_M, 32K context, 60 TPS, text only |
| `nemotron-3-nano-4b` | Text (LLM) | llama.cpp (CUDA) | Nemotron 3 Nano 4B, Q8_0, 32K context, 45 TPS |
| `qwen3.5-4b` | Text (LLM) | llama.cpp (CUDA) | Qwen3.5 4B, Q8_0, 32K context, 37 TPS, vision-capable |
| `qwen3.5-9b` | Text (LLM) | llama.cpp (CUDA) | Qwen3.5 9B, Q4_K_M, 32K context, 31 TPS, vision-capable |
| `flux.3-image-klein` | Image | stable-diffusion.cpp (CUDA) | FLUX.3 Image Klein 5.6B, Q4_K, 16-step distilled, Qwen3-VL 4B encoder (default) |
| `flux.2-klein-4b` | Image | stable-diffusion.cpp (CUDA) | FLUX.2 Klein 4B, Q4_0, four-step distilled (fastest) |
| `fastwan2.2-ti2v-5b` | Video | FastVideo (WSL/CUDA) | FastWan2.2 TI2V 5B, FP8, three-step generation |
| `kokoro-82m` | Audio (TTS) | sherpa-onnx (CPU) | Kokoro 82M, 11 voices, WAV output |
| `parakeet-tdt-0.6b-v3` | Audio (STT) | sherpa-onnx (CPU) | Parakeet TDT 0.6B v3 INT8, greedy decoding |

### Runtime lifecycle states

Every model runtime passes through these states:

| Status | Description |
| --- | --- |
| `unloaded` | No model process is active |
| `loading` | Model weights are being loaded into memory |
| `ready` | The model is accepting inference requests |
| `ejecting` | The model process is shutting down |
| `error` | The model process failed unexpectedly |

---

### API route index

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/health` | Health check for all runtimes |
| `GET` | `/moe/models` | Every configured model with its live status (localhost only) |
| `POST` | `/moe/load` | Load a model, ejecting conflicting GPU runtimes (localhost only) |
| `POST` | `/moe/eject` | Eject one model, one kind, or everything (localhost only) |
| `POST` | `/moe/shutdown` | Eject everything and exit the app (localhost only) |
| `GET` | `/v1/models` | List loaded models |
| `POST` | `/v1/chat/completions` | Text generation (streaming and non-streaming) |
| `POST` | `/v1/images/generations` | Image generation |
| `POST` | `/v1/videos` | Create a video generation job |
| `POST` | `/v1/videos/generations` | Convenience alias for `POST /v1/videos` |
| `GET` | `/v1/videos/{id}` | Poll video job status |
| `GET` | `/v1/videos/{id}/content` | Download completed video as MP4 |
| `DELETE` | `/v1/videos/{id}` | Cancel/delete a video job |
| `POST` | `/v1/audio/speech` | Text-to-speech synthesis |
| `POST` | `/v1/audio/transcriptions` | Speech-to-text transcription |
| `OPTIONS` | `/{**path}` | CORS preflight (returns 204) |

---

### `GET /health`

Returns the aggregate readiness of all runtimes. This endpoint does **not** require the `/v1` prefix.

#### Request

```
GET http://127.0.0.1:8081/health
```

No request body or query parameters.

#### Response — `200 OK`

```json
{
  "app": "moe-model-manager",
  "status": "ready",
  "text_model": "ready",
  "image_model": "unloaded",
  "speech_to_text": "ready",
  "text_to_speech": "ready",
  "video_model": "unloaded"
}
```

| Field | Type | Description |
| --- | --- | --- |
| `app` | `string` | Always `"moe-model-manager"`; identifies this server |
| `status` | `string` | `"ready"` if **any** runtime is ready; `"unloaded"` otherwise |
| `text_model` | `string` | Lifecycle state of the LLM runtime (`unloaded` \| `loading` \| `ready` \| `ejecting` \| `error`) |
| `image_model` | `string` | Lifecycle state of the image runtime |
| `speech_to_text` | `string` | Lifecycle state of the Parakeet STT runtime |
| `text_to_speech` | `string` | Lifecycle state of the Kokoro TTS runtime |
| `video_model` | `string` | Lifecycle state of the video runtime |

---

### Model control API (localhost only)

These routes load and eject models without the window. They answer only callers on this PC: a LAN caller (when network access is on) or any request with an `Origin` header (a browser page) gets `403`.

Text, image, and video share the GPU, so loading one ejects the other two first, exactly like the app. Speech-to-text and text-to-speech run on the CPU and never conflict. Loading a model that is already ready does nothing.

#### `GET /moe/models`

```json
{
  "models": [
    { "id": "gemma-4-26b-a4b", "name": "Gemma 4 26B A4B", "kind": "text", "status": "ready", "detail": null },
    { "id": "flux.3-image-klein", "name": "FLUX.3 Image Klein", "kind": "image", "status": "unloaded", "detail": null },
    { "id": "flux.2-klein-4b", "name": "FLUX.2 Klein 4B", "kind": "image", "status": "unloaded", "detail": null },
    { "id": "parakeet-tdt-0.6b-v3", "name": "NVIDIA Parakeet TDT 0.6B v3", "kind": "speech-to-text", "status": "unloaded", "detail": null }
  ]
}
```

`kind` is `text`, `image`, `video`, `speech-to-text`, or `text-to-speech`. `status` uses the [lifecycle states](#runtime-lifecycle-states); `detail` holds the last load error.

#### `POST /moe/load`

```bash
curl -X POST http://127.0.0.1:8081/moe/load -H "Content-Type: application/json" -d '{"model":"gemma-4-26b-a4b"}'
```

| Field | Type | Description |
| --- | --- | --- |
| `model` | `string` | Required model id from `GET /moe/models` |
| `wait` | `bool` | Default `true`: respond `200` with the ready model. `false`: respond `202` at once and poll `GET /moe/models` |

Returns `404` for an unknown id and `500` with the reason when loading fails. The load continues even if the caller disconnects.

#### `POST /moe/eject`

Body is one of `{"model":"<id>"}`, `{"kind":"text|image|video|speech-to-text|text-to-speech"}`, or `{"kind":"all"}`. Returns the updated model list.

#### `POST /moe/shutdown`

Returns `202 {"status":"shutting_down"}`, then ejects every model and exits the app.

---

### `GET /v1/models`

Proxied to the currently loaded backend. Returns the model list from whichever runtime is active, following OpenAI's model list format.

#### Request

```
GET http://127.0.0.1:8081/v1/models
```

#### Response — `200 OK`

```json
{
  "object": "list",
  "data": [
    {
      "id": "gemma-4-26b-a4b",
      "object": "model",
      "owned_by": "local"
    }
  ]
}
```

#### Error — `503 Service Unavailable`

Returned when no model of the appropriate type is loaded.

```json
{
  "error": {
    "message": "No model is loaded. Load a model in the desktop app first.",
    "type": "server_error"
  }
}
```

---

### `POST /v1/chat/completions`

Standard OpenAI chat completions endpoint. Supports both streaming (SSE) and non-streaming responses. Gemma, Inkling, Qwen4, Qwen3.6 and Qwen3.5 accept text and images. Nemotron Omni accepts interleaved text, image, audio, and video content.

**Prerequisite:** A text model from [Model identifiers](#model-identifiers) must be loaded.

#### Request body — Text only

```json
{
  "model": "gemma-4-26b-a4b",
  "messages": [
    {
      "role": "system",
      "content": "You are a helpful assistant."
    },
    {
      "role": "user",
      "content": "Explain Mixture-of-Experts models in three sentences."
    }
  ],
  "stream": true,
  "temperature": 0.2
}
```

#### Request body — Multimodal (vision)

```json
{
  "model": "qwen3.6-35b-a3b",
  "messages": [
    {
      "role": "user",
      "content": [
        {
          "type": "text",
          "text": "What is shown in this image?"
        },
        {
          "type": "image_url",
          "image_url": {
            "url": "data:image/png;base64,iVBORw0KGgo..."
          }
        }
      ]
    }
  ],
  "stream": false
}
```

#### Request body — Nemotron audio/video with reasoning disabled

Use `input_audio` or `input_video`; `data` accepts either raw base64 or a data URL, while `url` accepts a reachable media URL. Place audio/video items before their text question, matching NVIDIA's reference Nemotron format. The public app API automatically removes data-URL prefixes before forwarding audio/video to llama.cpp. The desktop app performs the same normalization and ordering for local attachments. If calling `llama-server` directly instead of port 8081, send raw base64 for audio and video.

```json
{
  "model": "nemotron-3-nano-omni-30b-a3b",
  "messages": [
    {
      "role": "user",
      "content": [
        {
          "type": "input_audio",
          "input_audio": {
            "data": "data:audio/wav;base64,UklGR..."
          }
        },
        {
          "type": "input_video",
          "input_video": {
            "data": "data:video/mp4;base64,AAAAIGZ0eXB..."
          }
        },
        {
          "type": "text",
          "text": "Transcribe the speech and summarize the visible events."
        }
      ]
    }
  ],
  "chat_template_kwargs": {
    "enable_thinking": false
  },
  "stream": false,
  "max_tokens": 256
}
```

| Field | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `model` | `string` | Yes | — | Model identifier |
| `messages` | `array` | Yes | — | Array of message objects with `role` and `content` |
| `messages[].role` | `string` | Yes | — | `"system"`, `"user"`, or `"assistant"` |
| `messages[].content` | `string\|array` | Yes | — | Text string or multimodal content array |
| `stream` | `boolean` | No | `false` | Enable SSE streaming |
| `stream_options` | `object` | No | — | Set `{"include_usage": true}` for usage in final SSE chunk (auto-injected by proxy) |
| `temperature` | `number` | No | `0.2` | Sampling temperature |
| `chat_template_kwargs.enable_thinking` | `boolean` | No | `false` | Enables or disables the reasoning trace on chat models that support it (LFM2.5 always reasons); the proxy injects `false` when the field is absent |
| `reasoning_budget_tokens` | `integer` | No | `-1` (unbounded) | Caps the thinking channel at N tokens so the visible answer is still produced; also accepted as `thinking_budget_tokens` |

##### Multimodal content array items

| Field | Type | Description |
| --- | --- | --- |
| `type` | `string` | `"text"`, `"image_url"`, `"input_audio"`, or `"input_video"` |
| `text` | `string` | The text content (when `type` is `"text"`) |
| `image_url.url` | `string` | HTTP URL or `data:image/...;base64,...` data URL (when `type` is `"image_url"`) |
| `input_audio.data` / `input_audio.url` | `string` | Raw base64, data URL, or reachable URL (Nemotron Omni; the app proxy normalizes data URLs) |
| `input_video.data` / `input_video.url` | `string` | Raw base64, data URL, or reachable URL (Nemotron Omni; the app proxy normalizes data URLs); direct API callers should add a separate `input_audio` item when embedded audio must also be analyzed |

> **Media limits:** Desktop limits are 20 MB for images, 64 MB for audio, and 180 MB for video. The API accepts request bodies up to 256 MB. Multimodal projectors run in system RAM to preserve GPU VRAM.

#### Response — Non-streaming `200 OK`

```json
{
  "id": "chatcmpl-abc123",
  "object": "chat.completion",
  "created": 1722630000,
  "model": "gemma-4-26b-a4b",
  "choices": [
    {
      "index": 0,
      "message": {
        "role": "assistant",
        "content": "Mixture-of-Experts (MoE) models use a gating network..."
      },
      "finish_reason": "stop"
    }
  ],
  "usage": {
    "prompt_tokens": 42,
    "completion_tokens": 87,
    "total_tokens": 129
  },
  "timings": {
    "predicted_per_second": 51.51,
    "predicted_ms": 1688.72
  }
}
```

#### Response — Streaming (SSE)

Each chunk is prefixed with `data: `:

```
data: {"id":"chatcmpl-abc123","object":"chat.completion.chunk","choices":[{"index":0,"delta":{"role":"assistant","content":"Mixture"},"finish_reason":null}]}

data: {"id":"chatcmpl-abc123","object":"chat.completion.chunk","choices":[{"index":0,"delta":{"content":"-of-"},"finish_reason":null}]}

data: {"id":"chatcmpl-abc123","object":"chat.completion.chunk","choices":[{"index":0,"delta":{},"finish_reason":"stop"}],"usage":{"prompt_tokens":42,"completion_tokens":87,"total_tokens":129}}

data: [DONE]
```

| Response field | Type | Description |
| --- | --- | --- |
| `id` | `string` | Unique completion identifier |
| `model` | `string` | Model that generated the response |
| `choices[].message.content` | `string` | Full assistant reply (non-streaming) |
| `choices[].delta.content` | `string` | Incremental text token (streaming) |
| `choices[].finish_reason` | `string\|null` | `"stop"`, `"length"`, or `null` when in progress |
| `usage.prompt_tokens` | `integer` | Tokens in the prompt |
| `usage.completion_tokens` | `integer` | Tokens generated |
| `timings.predicted_per_second` | `number` | Sustained token generation rate (TPS) |
| `timings.predicted_ms` | `number` | Total generation time in milliseconds |

---

### `POST /v1/images/generations`

Generate an image with the loaded FLUX model (FLUX.3 Image Klein by default, or FLUX.2 Klein).

**Prerequisite:** An image model (`flux.3-image-klein` or `flux.2-klein-4b`) must be loaded with `POST /moe/load`. The request is served by whichever image model is loaded.

#### Request body

```json
{
  "model": "flux.3-image-klein",
  "prompt": "A tiny glass greenhouse on a mossy forest floor at sunrise",
  "n": 1,
  "size": "512x512",
  "response_format": "b64_json"
}
```

| Field | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `model` | `string` | Yes | — | `"flux.3-image-klein"` or `"flux.2-klein-4b"` (the loaded model answers) |
| `prompt` | `string` | Yes | — | Text description of the desired image |
| `n` | `integer` | No | `1` | Number of images (currently only `1` is supported) |
| `size` | `string` | No | `"512x512"` | Image dimensions. Supported: `"512x512"`, `"768x768"` |
| `response_format` | `string` | No | `"b64_json"` | Output format. Currently returns base64-encoded PNG |
| `output_format` | `string` | No | `"png"` | Image file format |

#### Response — `200 OK`

```json
{
  "created": 1722630000,
  "data": [
    {
      "b64_json": "/9j/4AAQSkZJRgABAQ..."
    }
  ]
}
```

| Response field | Type | Description |
| --- | --- | --- |
| `created` | `integer` | Unix timestamp of generation |
| `data` | `array` | Array of generated image objects |
| `data[].b64_json` | `string` | Base64-encoded PNG image data |

#### Python example

```python
from base64 import b64decode
from openai import OpenAI

client = OpenAI(base_url="http://127.0.0.1:8081/v1", api_key="local")
result = client.images.generate(
    model="flux.3-image-klein",
    prompt="A tiny glass greenhouse on a mossy forest floor at sunrise",
    size="512x512",
    response_format="b64_json",
)
with open("flux.png", "wb") as output:
    output.write(b64decode(result.data[0].b64_json))
```

---

### `POST /v1/videos`

Create an asynchronous video generation job. The response returns immediately with a job ID. Use `GET /v1/videos/{id}` to poll for completion and `GET /v1/videos/{id}/content` to download the result.

`POST /v1/videos/generations` is accepted as a convenience alias and routes to the same handler.

**Prerequisite:** The video model (`fastwan2.2-ti2v-5b`) must be loaded.

#### Request body

```json
{
  "model": "fastwan2.2-ti2v-5b",
  "prompt": "A cinematic macro shot of raindrops rolling across a red maple leaf",
  "size": "448x448",
  "fps": 16,
  "num_frames": 49,
  "num_inference_steps": 3,
  "guidance_scale": 1.0,
  "seed": 42
}
```

| Field | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `model` | `string` | Yes | — | Must be `"fastwan2.2-ti2v-5b"` |
| `prompt` | `string` | Yes | — | Text description of the desired video |
| `size` | `string` | No | `"448x448"` | Output dimensions (`"384x384"`, `"448x448"`, `"512x512"`) |
| `fps` | `integer` | No | `16` | Output frame rate |
| `num_frames` | `integer` | No | `49` | Number of frames to generate (`25`, `49`, `81`) |
| `num_inference_steps` | `integer` | No | `3` | Denoising steps (distilled model uses 3) |
| `guidance_scale` | `number` | No | `1.0` | Classifier-free guidance scale |
| `seed` | `integer` | No | random | Random seed for reproducibility |

#### Response — `200 OK` (job created)

```json
{
  "id": "vid_a1b2c3d4e5f6",
  "status": "queued",
  "model": "fastwan2.2-ti2v-5b",
  "prompt": "A cinematic macro shot of raindrops rolling across a red maple leaf",
  "size": "448x448",
  "fps": 16,
  "num_frames": 49,
  "num_inference_steps": 3
}
```

### `GET /v1/videos/{id}`

Poll the status of a video generation job.

#### Response — `200 OK` (in progress)

```json
{
  "id": "vid_a1b2c3d4e5f6",
  "status": "queued",
  "model": "fastwan2.2-ti2v-5b"
}
```

#### Response — `200 OK` (completed)

```json
{
  "id": "vid_a1b2c3d4e5f6",
  "status": "completed",
  "model": "fastwan2.2-ti2v-5b",
  "size": "448x448",
  "seconds": "3.0625",
  "inference_time_s": 458.15
}
```

| Field | Type | Description |
| --- | --- | --- |
| `id` | `string` | Unique job identifier |
| `status` | `string` | `"queued"`, `"in_progress"`, `"completed"`, or `"failed"` |
| `model` | `string` | Model that is generating the video |
| `size` | `string` | Output resolution (present when completed) |
| `seconds` | `string` | Video duration in seconds (present when completed) |
| `inference_time_s` | `number` | Total GPU inference time in seconds (present when completed) |
| `error` | `string` | Error description (present when failed) |

### `GET /v1/videos/{id}/content`

Download the completed video as an MP4 binary stream.

#### Response — `200 OK`

- **Content-Type:** `video/mp4`
- **Body:** Raw MP4 bytes

### `DELETE /v1/videos/{id}`

Cancel or delete a video generation job.

#### Complete video generation workflow (PowerShell)

```powershell
$body = @{
    model = 'fastwan2.2-ti2v-5b'
    prompt = 'A cinematic macro shot of raindrops rolling across a red maple leaf'
    size = '448x448'
    fps = 16
    num_frames = 49
    num_inference_steps = 3
} | ConvertTo-Json

$job = Invoke-RestMethod `
    -Uri 'http://127.0.0.1:8081/v1/videos' `
    -Method Post `
    -ContentType 'application/json' `
    -Body $body

do {
    Start-Sleep -Seconds 2
    $job = Invoke-RestMethod -Uri "http://127.0.0.1:8081/v1/videos/$($job.id)"
} while ($job.status -eq 'queued')

Invoke-WebRequest `
    -Uri "http://127.0.0.1:8081/v1/videos/$($job.id)/content" `
    -OutFile '.\fastwan.mp4'
```

---

### `POST /v1/audio/speech`

Synthesize speech from text using the Kokoro TTS model.

**Prerequisite:** The text-to-speech model (`kokoro-82m`) must be loaded.

#### Request body

```json
{
  "model": "kokoro-82m",
  "input": "This speech was generated completely locally.",
  "voice": "af_heart",
  "response_format": "wav",
  "speed": 1.0
}
```

| Field | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `model` | `string` | No | `"kokoro-82m"` | TTS model identifier |
| `input` | `string` | Yes | — | Text to synthesize into speech |
| `voice` | `string` | No | `"af_heart"` | Voice identifier (see available voices table below) |
| `response_format` | `string` | No | `"wav"` | Output audio format (currently only `"wav"` is supported) |
| `speed` | `number` | No | `1.0` | Speech speed multiplier. Range: `0.5` – `2.0` |

#### Available voices

| Voice ID | Display name | Speaker ID |
| --- | --- | ---: |
| `af_heart` | Heart · American female | 3 |
| `af_bella` | Bella · American female | 2 |
| `af_nova` | Nova · American female | 7 |
| `af_sarah` | Sarah · American female | 9 |
| `af_sky` | Sky · American female | 10 |
| `am_adam` | Adam · American male | 11 |
| `am_eric` | Eric · American male | 13 |
| `am_liam` | Liam · American male | 15 |
| `am_michael` | Michael · American male | 16 |
| `bf_emma` | Emma · British female | 28 |
| `bm_george` | George · British male | 31 |

#### Response — `200 OK`

- **Content-Type:** `audio/wav`
- **Body:** Raw WAV audio bytes (PCM 16-bit, mono)

#### PowerShell example

```powershell
$speech = @{
    model = 'kokoro-82m'
    input = 'This speech was generated completely locally.'
    voice = 'af_heart'
    response_format = 'wav'
    speed = 1.0
} | ConvertTo-Json

Invoke-WebRequest `
    -Uri 'http://127.0.0.1:8081/v1/audio/speech' `
    -Method Post `
    -ContentType 'application/json' `
    -Body $speech `
    -OutFile '.\speech.wav'
```

#### Python example

```python
from openai import OpenAI

client = OpenAI(base_url="http://127.0.0.1:8081/v1", api_key="local")
response = client.audio.speech.create(
    model="kokoro-82m",
    input="This speech was generated completely locally.",
    voice="af_heart",
    response_format="wav",
    speed=1.0,
)
response.stream_to_file("speech.wav")
```

---

### `POST /v1/audio/transcriptions`

Transcribe audio using the Parakeet STT model.

**Prerequisite:** The speech-to-text model (`parakeet-tdt-0.6b-v3`) must be loaded.

#### Request — `multipart/form-data`

| Field | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `file` | `file` | Yes | — | WAV audio file to transcribe |
| `model` | `string` | No | `"parakeet-tdt-0.6b-v3"` | STT model identifier |
| `response_format` | `string` | No | `"json"` | `"json"` for structured output, `"text"` for plain text |

#### cURL example

```bash
curl http://127.0.0.1:8081/v1/audio/transcriptions \
    -F file=@speech.wav \
    -F model=parakeet-tdt-0.6b-v3
```

#### Response — JSON format `200 OK`

```json
{
  "text": "this speech was generated completely locally",
  "duration": 3.59,
  "tokens": [
    "this", " speech", " was", " generated", " completely", " locally"
  ],
  "timestamps": [
    0.0, 0.32, 0.72, 0.88, 1.28, 1.68
  ]
}
```

| Field | Type | Description |
| --- | --- | --- |
| `text` | `string` | Full transcribed text |
| `duration` | `number` | Audio duration in seconds |
| `tokens` | `array<string>` | Individual recognized tokens |
| `timestamps` | `array<number>` | Start time (seconds) for each token |

#### Response — Text format `200 OK`

When `response_format=text`:

```
this speech was generated completely locally
```

- **Content-Type:** `text/plain; charset=utf-8`

---

### Error responses

All errors follow the standard OpenAI error envelope:

```json
{
  "error": {
    "message": "Descriptive error message.",
    "type": "server_error"
  }
}
```

| HTTP status | Condition |
| --- | --- |
| `400 Bad Request` | Invalid request body, missing required fields, or unsupported format |
| `404 Not Found` | Unknown endpoint or video job not found |
| `413 Payload Too Large` | Request body exceeds 256 MB |
| `503 Service Unavailable` | The required model runtime is not loaded |

---

## Architecture diagrams

### System-level architecture

```mermaid
graph TB
    subgraph ExternalClients["External Clients"]
        PY["Python / OpenAI SDK"]
        PS["PowerShell / cURL"]
        APP["Any HTTP Client"]
    end

    subgraph MoEApp["MoE Model Manager · WinUI 3 · Port 8081"]
        PROXY["OpenAiProxyService<br/>Reverse Proxy + Telemetry"]
        HEALTH["Health Endpoint"]
        CORS["CORS Handler"]
    end

    subgraph Backends["Backend Runtimes"]
        LLAMA["llama-server<br/>Port 8092"]
        SD["sd-server<br/>Port 8093"]
        FV["FastVideo WSL<br/>Port 8094"]
        AUDIO["sherpa-onnx<br/>In-process CPU"]
    end

    PY & PS & APP -->|"HTTP loopback"| PROXY
    PROXY -->|"/v1/chat/completions<br/>/v1/models"| LLAMA
    PROXY -->|"/v1/images/generations"| SD
    PROXY -->|"/v1/videos/**"| FV
    PROXY -->|"/v1/audio/**"| AUDIO
    PROXY --> HEALTH
    PROXY --> CORS

    style MoEApp fill:#1a1a2e,stroke:#e94560,stroke-width:2px,color:#eee
    style ExternalClients fill:#16213e,stroke:#0f3460,stroke-width:2px,color:#eee
    style Backends fill:#0f3460,stroke:#533483,stroke-width:2px,color:#eee
```

### Port allocation

| Port | Backend | Process | Binding |
| --- | --- | --- | --- |
| `8081` | OpenAI Proxy | WinUI 3 (Kestrel) | `127.0.0.1` |
| `8092` | llama-server | External process | `127.0.0.1` |
| `8093` | sd-server | External process | `127.0.0.1` |
| `8094` | FastVideo | WSL process | `127.0.0.1` |
| — | sherpa-onnx | In-process | N/A |

---

### Model 1: Qwen3.6 35B A3B — Text generation (MoE LLM)

```mermaid
graph TB
    subgraph QwenModel["Qwen3.6 35B A3B · Q4_K_M GGUF"]
        direction TB

        subgraph Input["Input Processing"]
            TOK["Tokenizer<br/>Jinja Chat Template"]
            VP["Vision Projector<br/>mmproj Q8_0 GGUF<br/>CPU-resident"]
        end

        subgraph MoEArch["MoE Transformer Architecture"]
            direction TB
            EMB["Token Embedding Layer"]
            
            subgraph ExpertRouting["Expert Routing · 60 Layers"]
                GATE["Gating Network<br/>Top-K Router"]
                subgraph GPUExperts["GPU Experts · 30 Layers"]
                    GE["Active Expert FFN Blocks<br/>CUDA · RTX 4060"]
                end
                subgraph CPUExperts["CPU Experts · 30 Layers"]
                    CE["Offloaded Expert FFN Blocks<br/>14 P-core Threads"]
                end
            end

            ATT["Self-Attention Layers<br/>Flash Attention · F16 KV Cache<br/>8,192 Context Window"]
            NORM["RMS Normalization"]
            LMH["Language Model Head"]
        end

        subgraph Output["Output"]
            DEC["Token Decoder<br/>Direct Decoding · MTP Off<br/>41.18 TPS"]
        end

        TOK --> EMB
        VP -.->|"image tokens"| EMB
        EMB --> ATT
        ATT --> GATE
        GATE -->|"selected experts"| GE
        GATE -->|"offloaded experts"| CE
        GE & CE --> NORM
        NORM --> LMH
        LMH --> DEC
    end

    style QwenModel fill:#1a1a2e,stroke:#e94560,stroke-width:2px,color:#eee
    style Input fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
    style MoEArch fill:#0f3460,stroke:#533483,stroke-width:1px,color:#eee
    style ExpertRouting fill:#1a1a3e,stroke:#533483,stroke-width:1px,color:#eee
    style GPUExperts fill:#1e4d2b,stroke:#2d8d46,stroke-width:1px,color:#eee
    style CPUExperts fill:#4d3319,stroke:#8d6b2d,stroke-width:1px,color:#eee
    style Output fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
```

#### Qwen configuration summary

| Parameter | Value |
| --- | --- |
| Quantization | Q4_K_M |
| Context size | 8,192 tokens |
| GPU layers | All 999 (limited by VRAM) |
| CPU MoE layers | 30 |
| KV cache type | F16 (key and value) |
| CPU threads | 14 (P-cores) |
| Vision projector | Q8_0, CPU-resident (no GPU offload) |
| Vision token budget | 1,024 tokens |
| MTP (speculative) | Disabled |
| Flash attention | On |
| Measured TPS | 41.18 (sustained) |

---

### Model 2: Gemma 4 26B A4B — Text generation (MoE LLM with MTP)

```mermaid
graph TB
    subgraph GemmaModel["Gemma 4 26B A4B · QAT UD-Q4_K_XL"]
        direction TB

        subgraph Input["Input Processing"]
            TOK["Tokenizer<br/>Jinja Chat Template"]
            VP["Vision Projector<br/>mmproj F16 GGUF<br/>CPU-resident"]
        end

        subgraph MoEArch["MoE Transformer Architecture"]
            direction TB
            EMB["Token Embedding Layer"]

            subgraph ExpertRouting["Expert Routing"]
                GATE["Gating Network<br/>Top-K Router"]
                subgraph GPULayers["GPU Experts"]
                    GE["Active Expert FFN Blocks<br/>CUDA · RTX 4060"]
                end
                subgraph CPULayers["CPU Experts · 20 Layers"]
                    CE["Offloaded Expert FFN Blocks<br/>16 Threads"]
                end
            end

            ATT["Self-Attention Layers<br/>Flash Attention · Q4_0 KV Cache<br/>65,536 Context Window"]
            NORM["RMS Normalization"]
            LMH["Language Model Head"]
        end

        subgraph Speculation["MTP Speculative Decoding"]
            DRAFT["MTP Draft Model<br/>Q8_0 GGUF · GPU-resident"]
            VERIFY["Verification Step<br/>Accept / Reject Drafts"]
        end

        subgraph Output["Output"]
            DEC["Token Decoder<br/>Draft Length 2 · 50.54 TPS"]
        end

        TOK --> EMB
        VP -.->|"image tokens"| EMB
        EMB --> ATT
        ATT --> GATE
        GATE -->|"selected"| GE
        GATE -->|"offloaded"| CE
        GE & CE --> NORM
        NORM --> LMH
        LMH --> DRAFT
        DRAFT -->|"2 draft tokens"| VERIFY
        VERIFY --> DEC
    end

    style GemmaModel fill:#1a1a2e,stroke:#e94560,stroke-width:2px,color:#eee
    style Input fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
    style MoEArch fill:#0f3460,stroke:#533483,stroke-width:1px,color:#eee
    style ExpertRouting fill:#1a1a3e,stroke:#533483,stroke-width:1px,color:#eee
    style GPULayers fill:#1e4d2b,stroke:#2d8d46,stroke-width:1px,color:#eee
    style CPULayers fill:#4d3319,stroke:#8d6b2d,stroke-width:1px,color:#eee
    style Speculation fill:#3d1a4d,stroke:#7b2d8d,stroke-width:1px,color:#eee
    style Output fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
```

#### Gemma configuration summary

| Parameter | Value |
| --- | --- |
| Quantization | QAT UD-Q4_K_XL |
| Context size | 65,536 tokens |
| GPU layers | All 999 (limited by VRAM) |
| CPU MoE layers | 20 |
| KV cache type | Q4_0 (key and value) |
| CPU threads | 16 |
| Vision projector | F16, CPU-resident |
| MTP draft model | Q8_0 GGUF, GPU-resident |
| MTP draft length | 2 tokens |
| Flash attention | On |
| Measured TPS | 50.54 (sustained) |

---

### Model 3: Nemotron 3 Nano Omni 30B A3B — Multimodal understanding

```mermaid
graph LR
    TXT["Text"] --> PROJ["Nemotron chat template"]
    IMG["Image"] --> MMP["Multimodal projector · CPU"]
    AUD["Audio"] --> MMP
    VID["Video · 4 uniformly sampled frames"] --> MMP
    MMP --> LLM["30B-A3B hybrid MoE · 52 layers"]
    PROJ --> LLM
    LLM --> MODE{"Reasoning enabled?"}
    MODE -->|"Yes"| THINK["Reasoning + answer"]
    MODE -->|"No"| DIRECT["Direct answer"]
```

| Parameter | Value |
| --- | --- |
| Checkpoint | Nemotron-3-Nano-Omni-30B-A3B-Reasoning APEX-I-Nano GGUF |
| Active parameters | Approximately 3B per token |
| Context size | 8,192 tokens |
| CPU MoE layers | 40 (later expert weights use GPU) |
| KV cache type | Q8_0 (key and value) |
| CPU threads | 16 |
| Multimodal projector | `mmproj-combined-F16.gguf`, 2.783 GiB, CPU-resident |
| Inputs | Text, image, audio, video |
| Output | Streaming text |
| Reasoning | Per-request `enable_thinking` toggle |
| Measured generation | 38.83 TPS median; 39.74 TPS best warm run |

#### Nemotron GPU-offload tuning on RTX 4060 8 GB

The safe all-CPU-expert profile left most VRAM unused. Screening the same 8K/Q8 configuration showed that 40 CPU MoE layers is the best boundary before VRAM saturation:

| CPU MoE layers | Dedicated VRAM | Screening TPS |
| ---: | ---: | ---: |
| 52 | 3.21 GB | 21.96 |
| 44 | 5.93 GB | 23.94 |
| **40** | **7.28 GB** | **26.32** |
| 38 | 7.78 GB | 24.55 |

A longer three-run confirmation at 40 layers produced 28.21, 39.74, and 38.83 TPS (38.83 median). The equivalent 52-layer confirmation produced 22.51, 30.81, and 31.11 TPS (30.81 median). The optimized profile therefore improves warm sustained generation by about 26% while retaining roughly 0.7–1.0 GB of dedicated-VRAM headroom. Task Manager may not show a perfectly flat 100% GPU graph because CPU expert routing and autoregressive synchronization alternate with CUDA work.

Moving two additional expert layers to the GPU (`-ncmoe 38`) filled roughly 7.78 GB of dedicated VRAM and reduced screening speed to 24.55 TPS. Lower-bit KV caches, a 2K context, 14 or 28 threads, and the Ultimate Performance power plan were also tested; none beat the 40-layer profile. Disabling mmap briefly reached 40.47 TPS, but a five-run 512-token test declined from 40.38 to 34.77 TPS and had a 36.92 TPS median, so it is intentionally not enabled. Unlike Gemma, this Nemotron GGUF has no compatible MTP draft tensors, so Gemma's 50.54 TPS speculative-decoding advantage cannot be reproduced. A repeatable 50+ TPS target is therefore not realistic for this 19.55 GiB model-plus-projector stack on an 8 GB RTX 4060; the verified warm target is approximately 39 TPS.

The end-to-end local verification passed all five paths with the combined projector: direct text, reasoning text, image understanding, audio transcription, and video understanding. Desktop video input is converted locally into four uniformly sampled frames; FFmpeg also extracts its first audio stream and submits it as a companion audio item, preserving visible progression and spoken information without a cloud service.

---

### Model 4: FLUX.3 Image Klein — Image generation (Diffusion)

```mermaid
graph TB
    subgraph FLUXModel["FLUX.3 Image Klein 5.6B · Distilled 16-Step"]
        direction TB

        subgraph TextEncoding["Text Encoding Stage"]
            PROMPT["User Prompt"]
            QWEN["Qwen3-VL 4B Text Encoder<br/>Q4_K_M GGUF<br/>CUDA"]
            CLIP["Text Embeddings<br/>Conditioning Vector"]
        end

        subgraph DiffusionStage["Diffusion Stage · 16 Steps"]
            NOISE["Gaussian Noise<br/>Latent Space Initialization"]
            DIT["Diffusion Transformer<br/>Q4_K GGUF · CUDA<br/>Flash + SageAttention"]
            SCHED["Flow Matching Scheduler<br/>CFG Scale 1.0<br/>Random Seed"]
            DENOISE["Iterative Denoising<br/>16 Distilled Steps"]
        end

        subgraph Decoding["VAE Decoding Stage"]
            VAE["VAE Decoder<br/>safetensors · CUDA<br/>Direct Conv Mode"]
            PNG["PNG Output<br/>512×512 or 768×768"]
        end

        PROMPT --> QWEN
        QWEN --> CLIP
        CLIP --> DIT
        NOISE --> DIT
        DIT --> SCHED
        SCHED --> DENOISE
        DENOISE -->|"latent image"| VAE
        VAE --> PNG
    end

    style FLUXModel fill:#1a1a2e,stroke:#e94560,stroke-width:2px,color:#eee
    style TextEncoding fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
    style DiffusionStage fill:#0f3460,stroke:#533483,stroke-width:1px,color:#eee
    style Decoding fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
```

#### FLUX sub-model breakdown

| Sub-model | Format | Execution | Description |
| --- | --- | --- | --- |
| **Qwen3 4B Text Encoder** | Q4_K_M GGUF | CUDA GPU | Encodes prompt text into conditioning embeddings |
| **Diffusion Transformer** | Q4_0 GGUF | CUDA GPU | Denoises latent representations over 4 steps |
| **VAE Decoder** | safetensors | CUDA GPU | Decodes latent space into pixel-space PNG |

#### FLUX runtime arguments

| Argument | Value | Purpose |
| --- | --- | --- |
| `--backend` | `diffusion=CUDA0,te=CUDA0,vae=CUDA0` | All sub-models on GPU |
| `--steps` | `4` | Distilled denoising step count |
| `--cfg-scale` | `1.0` | Classifier-free guidance scale |
| `--seed` | `-1` | Random seed per generation |
| `--diffusion-fa` | (flag) | Flash attention for diffusion |
| `--vae-conv-direct` | (flag) | Direct convolution VAE mode |
| `--mmap` | (flag) | Memory-mapped weight loading |

---

### Model 5: FastWan2.2 TI2V 5B — Video generation (Diffusion)

```mermaid
graph TB
    subgraph FastWanModel["FastWan2.2 TI2V 5B · FP8 · 3-Step Distilled"]
        direction TB

        subgraph TextEnc["Text Encoding Stage"]
            PROMPT2["User Prompt"]
            UMT5["UMT5 Text Encoder<br/>3× safetensors Shards<br/>CPU Offloaded"]
            TOKENIZER["Tokenizer<br/>SentencePiece"]
            COND["Text Conditioning<br/>Embeddings"]
        end

        subgraph VideoGen["Video Diffusion Stage"]
            direction TB
            INIT["Noise Initialization<br/>Latent Video Tensor"]
            
            subgraph Transformer["DiT Transformer · Layerwise Offload"]
                LAYER["Transformer Layers<br/>FP8 Quantized<br/>One Layer on GPU at a Time"]
                OFFLOAD["Layerwise CPU ↔ GPU<br/>Memory Shuttle"]
            end

            DMD["DMD Scheduler<br/>Steps: [1000, 757, 522]<br/>3 Denoising Steps"]
        end

        subgraph Decode["VAE Decoding + Output"]
            VVAE["Video VAE Decoder<br/>safetensors · CPU Offloaded"]
            FFMPEG["H.264 Encoding<br/>MP4 Container"]
            MP4["Output MP4<br/>384–512px · 12–16 FPS"]
        end

        PROMPT2 --> TOKENIZER
        TOKENIZER --> UMT5
        UMT5 --> COND
        COND --> DMD
        INIT --> DMD
        DMD --> LAYER
        LAYER <--> OFFLOAD
        LAYER -->|"denoised latent video"| VVAE
        VVAE --> FFMPEG
        FFMPEG --> MP4
    end

    subgraph WSLHost["WSL 2 · Ubuntu"]
        PYTHON["Python + PyTorch<br/>CUDA Toolkit"]
        API["FastVideo HTTP Server<br/>Port 8094"]
    end

    FastWanModel --> API
    API --> PYTHON

    style FastWanModel fill:#1a1a2e,stroke:#e94560,stroke-width:2px,color:#eee
    style TextEnc fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
    style VideoGen fill:#0f3460,stroke:#533483,stroke-width:1px,color:#eee
    style Transformer fill:#1a1a3e,stroke:#7b2d8d,stroke-width:1px,color:#eee
    style Decode fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
    style WSLHost fill:#4d3319,stroke:#8d6b2d,stroke-width:2px,color:#eee
```

#### FastWan sub-model breakdown

| Sub-model | Format | Execution | Description |
| --- | --- | --- | --- |
| **UMT5 Text Encoder** | 3× safetensors shards | CPU offloaded | Encodes prompt text; too large for 8 GB VRAM |
| **Tokenizer** | SentencePiece | CPU | Tokenizes input prompt |
| **DiT Transformer** | safetensors (FP8 quantized) | GPU layerwise offload | Denoises latent video one layer at a time |
| **Video VAE Decoder** | safetensors | CPU offloaded | Decodes latent frames into pixel-space video |

#### FastWan pipeline configuration (YAML)

| Setting | Value | Description |
| --- | --- | --- |
| `transformer_quant` | `FP8` | Transformer quantization |
| `dit_layerwise` | `true` | One transformer layer on GPU at a time |
| `text_encoder` offload | `true` | UMT5 stays on CPU |
| `vae` offload | `true` | VAE decoding on CPU |
| `dmd_denoising_steps` | `[1000, 757, 522]` | Distilled timestep schedule |
| `workload_type` | `t2v` | Text-to-video pipeline |
| `num_gpus` | `1` | Single RTX 4060 |
| `tp_size` / `sp_size` | `1` / `1` | No tensor or sequence parallelism |

#### FastWan preset matrix

| Preset | Resolution | Frames | FPS | Duration | Steps | Expected gen time |
| --- | --- | ---: | ---: | --- | ---: | --- |
| Turbo | 384×384 | 25 | 12 | 2.08 s | 3 | ~7m 38s |
| **Balanced** | **448×448** | **49** | **16** | **3.06 s** | **3** | — |
| Quality | 512×512 | 81 | 16 | 5.06 s | 3 | — |

---

### Model 6: Audio — Parakeet STT + Kokoro TTS

```mermaid
graph TB
    subgraph AudioPipeline["Audio Pipeline · sherpa-onnx · In-Process CPU"]
        direction TB

        subgraph STT["Speech-to-Text · Parakeet TDT 0.6B v3 INT8"]
            WAV_IN["WAV Input<br/>16 kHz · PCM"]

            subgraph TransducerArch["Transducer Architecture"]
                FEAT["Feature Extractor<br/>80-dim Mel Spectrogram<br/>16 kHz Sample Rate"]
                ENC["Encoder<br/>encoder.int8.onnx<br/>NeMo Transducer"]
                DEC_STT["Decoder<br/>decoder.int8.onnx<br/>Prediction Network"]
                JOIN["Joiner<br/>joiner.int8.onnx<br/>Joint Network"]
            end

            GREEDY["Greedy Search Decoding"]
            TOKENS_OUT["Output: Text + Tokens + Timestamps"]

            WAV_IN --> FEAT
            FEAT --> ENC
            ENC --> JOIN
            DEC_STT --> JOIN
            JOIN --> GREEDY
            GREEDY --> TOKENS_OUT
        end

        subgraph TTS["Text-to-Speech · Kokoro 82M"]
            TEXT_IN["Text Input"]

            subgraph KokoroArch["Kokoro Architecture"]
                PHONEME["Phonemizer<br/>espeak-ng + lexicon-us-en<br/>Text → Phonemes"]
                VOICE_EMB["Voice Embedding<br/>voices.bin · 11 speakers<br/>Selected by Speaker ID"]
                SYNTH["Synthesis Model<br/>model.onnx<br/>82M Parameters"]
            end

            WAV_OUT["WAV Output<br/>PCM 16-bit · Mono<br/>Speed: 0.5× – 2.0×"]

            TEXT_IN --> PHONEME
            PHONEME --> SYNTH
            VOICE_EMB --> SYNTH
            SYNTH --> WAV_OUT
        end
    end

    style AudioPipeline fill:#1a1a2e,stroke:#e94560,stroke-width:2px,color:#eee
    style STT fill:#0f3460,stroke:#533483,stroke-width:1px,color:#eee
    style TTS fill:#0f3460,stroke:#533483,stroke-width:1px,color:#eee
    style TransducerArch fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
    style KokoroArch fill:#16213e,stroke:#0f3460,stroke-width:1px,color:#eee
```

#### Parakeet STT sub-model breakdown

| Sub-model | File | Description |
| --- | --- | --- |
| **Feature Extractor** | (built-in) | 80-dim Mel spectrogram at 16 kHz |
| **Encoder** | `encoder.int8.onnx` | NeMo Transducer encoder, INT8 quantized |
| **Decoder** | `decoder.int8.onnx` | Prediction network for autoregressive token generation |
| **Joiner** | `joiner.int8.onnx` | Joint network combining encoder and decoder outputs |
| **Tokens** | `tokens.txt` | Vocabulary file for decoding |

#### Kokoro TTS sub-model breakdown

| Sub-model | File | Description |
| --- | --- | --- |
| **Synthesis Model** | `model.onnx` | 82M-parameter neural TTS model |
| **Voice Embeddings** | `voices.bin` | Pre-computed speaker embeddings for 11 voices |
| **Phonemizer** | `espeak-ng-data/` + `lexicon-us-en.txt` | Text normalization and grapheme-to-phoneme conversion |
| **Token Vocabulary** | `tokens.txt` | Phoneme token vocabulary |
| **Dictionary** | `dict/` | Supplementary pronunciation dictionary |

#### Audio runtime configuration

| Parameter | Parakeet (STT) | Kokoro (TTS) |
| --- | --- | --- |
| Execution | CPU only | CPU only |
| Threads | 8 (configurable) | 8 (configurable) |
| ONNX provider | `cpu` | `cpu` |
| GPU memory | None | None |
| Decoding | Greedy search | N/A |
| Speed control | N/A | 0.5× – 2.0× |

---

### Request flow and proxy routing

```mermaid
sequenceDiagram
    participant Client as External Client
    participant Proxy as OpenAiProxyService<br/>Port 8081
    participant LLM as llama-server<br/>Port 8092
    participant IMG as sd-server<br/>Port 8093
    participant VID as FastVideo WSL<br/>Port 8094
    participant AUD as sherpa-onnx<br/>In-process

    Client->>Proxy: POST /v1/chat/completions
    Proxy->>Proxy: Read body, detect stream flag
    Proxy->>LLM: Forward POST (inject stream_options)
    LLM-->>Proxy: SSE stream or buffered JSON
    Proxy-->>Client: Forward response + record telemetry

    Client->>Proxy: POST /v1/images/generations
    Proxy->>IMG: Forward POST
    IMG-->>Proxy: JSON with b64_json
    Proxy-->>Client: Forward response + record telemetry

    Client->>Proxy: POST /v1/videos
    Proxy->>VID: Forward POST
    VID-->>Proxy: Job queued response
    Proxy-->>Client: Job ID + status

    Client->>Proxy: GET /v1/videos/{id}
    Proxy->>VID: Forward GET
    VID-->>Proxy: Status JSON
    Proxy-->>Client: Status (queued/completed)

    Client->>Proxy: POST /v1/audio/speech
    Proxy->>AUD: Synthesize in-process
    AUD-->>Proxy: WAV bytes
    Proxy-->>Client: audio/wav binary

    Client->>Proxy: POST /v1/audio/transcriptions
    Proxy->>AUD: Transcribe in-process
    AUD-->>Proxy: Text + tokens + timestamps
    Proxy-->>Client: JSON or plain text
```

---

### GPU exclusivity model

Only one GPU-bound model is active at a time on the RTX 4060 8 GB. Audio models run on CPU and can coexist with any GPU model.

```mermaid
graph LR
    subgraph GPU["RTX 4060 · 8 GB VRAM"]
        SLOT["Single Model Slot"]
    end

    QWEN["Qwen3.6<br/>LLM"] -->|"ejects others"| SLOT
    GEMMA["Gemma 4<br/>LLM"] -->|"ejects others"| SLOT
    FLUX["FLUX.3 Image Klein<br/>Image"] -->|"ejects others"| SLOT
    FAST["FastWan2.2<br/>Video"] -->|"ejects others"| SLOT

    subgraph CPU["System CPU · Unrestricted"]
        PARA["Parakeet STT"]
        KOKO["Kokoro TTS"]
    end

    PARA ---|"always available"| SLOT
    KOKO ---|"always available"| SLOT

    style GPU fill:#1e4d2b,stroke:#2d8d46,stroke-width:2px,color:#eee
    style CPU fill:#4d3319,stroke:#8d6b2d,stroke-width:2px,color:#eee
```

---

## Run from source

Requirements:

- Windows 11 x64
- NVIDIA RTX GPU with a current driver
- .NET 10 SDK and the Windows application development workload
- WSL 2 with Ubuntu and at least 24 GB assigned memory for video generation (64 GB host RAM recommended; 32 GB works by paging heavily)

Install or verify the pinned local runtime:

```powershell
Set-Location E:\Github\MoE
.\scripts\install-runtime.ps1
.\scripts\install-image-model.ps1
.\scripts\setup-video-runtime.ps1
.\scripts\setup-audio-models.ps1
```

Build and launch:

```powershell
dotnet build .\src\MoE.ModelManager\MoE.ModelManager.csproj -c Debug -p:Platform=x64
dotnet run --project .\src\MoE.ModelManager\MoE.ModelManager.csproj -c Debug -p:Platform=x64
```

If an LLM GGUF moves, edit its absolute path in [models.json](src/MoE.ModelManager/Configuration/models.json). FLUX paths live in [image-models.json](src/MoE.ModelManager/Configuration/image-models.json), FastWan settings live in [video-model.json](src/MoE.ModelManager/Configuration/video-model.json), and Parakeet/Kokoro paths and voices live in [audio-model.json](src/MoE.ModelManager/Configuration/audio-model.json).

## Fallback llama.cpp Web UI launchers

The desktop app is the normal launcher. These scripts are available as a direct llama.cpp fallback and expose both llama.cpp's built-in Web UI and its OpenAI-compatible API.

Gemma with the verified 64K-context Q8 MTP configuration:

```powershell
Set-Location E:\Github\MoE
.\scripts\start-gemma4.ps1
```

Qwen:

```powershell
.\scripts\start-qwen3.6.ps1
```

Both default to `http://127.0.0.1:8081`. Close the MoE Model Manager or choose another `-Port` before using a fallback launcher. Gemma accepts optional `-Context`, `-CpuMoeLayers`, and `-DraftTokens` parameters, but its defaults match the app's shipped configuration: a 65,536-token context with a Q4 KV cache.

## Use the OpenAI-compatible API

Load a model in the app first. By default the API listens only on loopback and does not require an API key.

### Allow devices on your LAN

On the app's **API & activity** page, turn on **Network access**; the change applies immediately. The app shows the LAN base URL, for example `http://192.168.1.25:8081/v1`. Run `scripts\enable-network-api-firewall.ps1` once to allow TCP port 8081 through the Windows **Private** network firewall profile.

LAN mode intentionally has no authentication, as requested. Only enable it on a trusted private network. It does not expose the service to the public internet unless you separately configure router port forwarding.

Python with the OpenAI client:

```python
from openai import OpenAI

client = OpenAI(base_url="http://127.0.0.1:8081/v1", api_key="local")
response = client.chat.completions.create(
    model="gemma-4-26b-a4b",
    messages=[{"role": "user", "content": "Explain MoE models briefly."}],
)
print(response.choices[0].message.content)
```

Both text models also accept images. The desktop Chat message box has an **Attach media** button with a preview. External clients use the standard OpenAI multimodal content array with either an HTTP image URL or a base64 data URL:

```python
import base64
from openai import OpenAI

client = OpenAI(base_url="http://127.0.0.1:8081/v1", api_key="local")
with open("screenshot.png", "rb") as image_file:
    image_url = "data:image/png;base64," + base64.b64encode(image_file.read()).decode()

response = client.chat.completions.create(
    model="qwen3.6-35b-a3b",
    messages=[{
        "role": "user",
        "content": [
            {"type": "text", "text": "What is shown in this image?"},
            {"type": "image_url", "image_url": {"url": image_url}},
        ],
    }],
)
print(response.choices[0].message.content)
```

Desktop attachment limits are 20 MB for images, 64 MB for audio, and 180 MB for video; the local API accepts request bodies up to 256 MB. Multimodal projectors remain in system RAM to preserve the RTX 4060's 8 GB VRAM for token generation.

PowerShell:

```powershell
$body = @{
    model = 'gemma-4-26b-a4b'
    messages = @(@{ role = 'user'; content = 'Give me three GPU inference tips.' })
    stream = $false
} | ConvertTo-Json -Depth 5

Invoke-RestMethod `
    -Uri 'http://127.0.0.1:8081/v1/chat/completions' `
    -Method Post `
    -ContentType 'application/json' `
    -Body $body
```

Text model IDs are `inkling-2-mini`, `gemma-4-26b-a4b`, `qwen4-35b-a3b`, `qwen3.6-35b-a3b`, `nemotron-3-nano-omni-30b-a3b`, `lfm2.5-8b-a1b`, `qwen3.5-9b`, `qwen3.5-4b`, `nemotron-3-nano-4b`, `qwen3-4b` and `qwen3-vl-4b`; image model IDs are `flux.3-image-klein` and `flux.2-klein-4b`; the video model ID is `fastwan2.2-ti2v-5b`. Audio endpoints accept `kokoro-82m` and `parakeet-tdt-0.6b-v3`. Requests from the built-in UI are labeled **Desktop**; requests from other processes are labeled **External**.

Load the relevant STT or TTS model in the app, then use its OpenAI-compatible speech endpoint. The first version intentionally uses WAV for both input and output:

```powershell
$speech = @{
    model = 'kokoro-82m'
    input = 'This speech was generated completely locally.'
    voice = 'af_heart'
    response_format = 'wav'
    speed = 1.0
} | ConvertTo-Json

Invoke-WebRequest `
    -Uri 'http://127.0.0.1:8081/v1/audio/speech' `
    -Method Post `
    -ContentType 'application/json' `
    -Body $speech `
    -OutFile '.\speech.wav'

curl.exe http://127.0.0.1:8081/v1/audio/transcriptions `
    -F file=@speech.wav `
    -F model=parakeet-tdt-0.6b-v3
```

`POST /v1/audio/transcriptions` returns text, duration, tokens, and timestamps. Set `response_format=text` for a plain-text response. Both endpoint timings appear in Request activity with their realtime factor.

Load FLUX in the app, then generate an image through the same API:

```python
from base64 import b64decode
from openai import OpenAI

client = OpenAI(base_url="http://127.0.0.1:8081/v1", api_key="local")
result = client.images.generate(
    model="flux.3-image-klein",
    prompt="A tiny glass greenhouse on a mossy forest floor at sunrise",
    size="512x512",
    response_format="b64_json",
)
with open("flux.png", "wb") as output:
    output.write(b64decode(result.data[0].b64_json))
```

The image endpoint is `POST /v1/images/generations`. Responses contain standard `data[].b64_json` image data and appear in the app's Request activity panel.

Load FastWan in the app, then create and download a video job through the same API:

```powershell
$body = @{
    model = 'fastwan2.2-ti2v-5b'
    prompt = 'A cinematic macro shot of raindrops rolling across a red maple leaf'
    size = '448x448'
    fps = 16
    num_frames = 49
    num_inference_steps = 3
} | ConvertTo-Json

$job = Invoke-RestMethod `
    -Uri 'http://127.0.0.1:8081/v1/videos' `
    -Method Post `
    -ContentType 'application/json' `
    -Body $body

do {
    Start-Sleep -Seconds 2
    $job = Invoke-RestMethod -Uri "http://127.0.0.1:8081/v1/videos/$($job.id)"
} while ($job.status -eq 'queued')

Invoke-WebRequest `
    -Uri "http://127.0.0.1:8081/v1/videos/$($job.id)/content" `
    -OutFile '.\fastwan.mp4'
```

The API supports `POST /v1/videos`, `GET /v1/videos/{id}`, `GET /v1/videos/{id}/content`, and `DELETE /v1/videos/{id}`. `POST /v1/videos/generations` is also accepted as a convenience alias.

---

## Build the installer

```powershell
Set-Location E:\Github\MoE
.\scripts\build-installer.ps1
```


- `artifacts\MoE.ModelManager_1.7.3.0_x64.msix`
- `artifacts\MoE.ModelManager-devcert.cer`

This is a locally signed development installer. Install it with:

```powershell
.\scripts\install-app.ps1
```

Approve the Windows administrator prompt, then select **Install** in App Installer. The helper verifies that the certificate matches the MSIX signer and imports it into **Local Computer → Trusted People**, which is the machine store App Installer checks. Do not choose the Current User certificate store. The private `.pfx`, generated output, runtime binaries, and model files are gitignored.

## Verification

```powershell
dotnet build .\src\MoE.ModelManager\MoE.ModelManager.csproj -c Release -p:Platform=x64
dotnet test .\src\MoE.ModelManager.Tests\MoE.ModelManager.Tests.csproj -c Release -p:Platform=x64

# Starts llama.cpp temporarily and verifies Nemotron direct text, reasoning,
# image, audio, and video understanding. Results are written under artifacts\nemotron-omni-test.
.\scripts\test-nemotron-omni.ps1
```

The Release build and focused tests cover multimodal attachment conversion, text/image/video model configuration, llama.cpp and stable-diffusion.cpp arguments, WSL path mapping, WAV decoding, invalid ports, and bounded request telemetry.
