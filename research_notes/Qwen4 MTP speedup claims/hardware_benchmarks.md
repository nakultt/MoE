# Qwen4-35B-A3B: measured tok/s with vs without MTP speculative decoding, by hardware

Research date: 2026-12-09. Qwen4-35B-A3B was released around 2026-12-03/04 (llama.cpp support from b12969, Dec 3). Official Qwen MTP weights were replaced on 2026-12-07. Every source below is a community or vendor-adjacent post from 2026-12-03 to 2026-12-09. Almost all numbers come from one source and one run set. Treat each row as single-source unless marked otherwise. Gain % values marked "(computed)" were calculated in these notes from the source's own baseline and MTP figures.

Abbreviations: d = draft depth (`--spec-draft-n-max` in llama.cpp, `num_speculative_tokens` in vLLM). acc = draft acceptance rate. TG = token generation (decode).

## Master table (table-ready)

| # | Hardware | Backend | Quant | MTP weights | d | Baseline tok/s | MTP tok/s | Gain | acc | Workload | Date | Source |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | RTX 3090 24GB | llama.cpp b12974 CUDA, Linux | UD-IQ4_XS | launch (built-in head) | 2 | 122.3 | 177.7 | +45% | 0.80 | greedy single chat, 512 out, 8K ctx | ~Dec 4-8 | [sudoingX/qwen4-35b-mtp](https://github.com/sudoingX/qwen4-35b-mtp) |
| 2 | RTX 3090 24GB | llama.cpp b12974 | UD-IQ4_XS, f16 KV | launch | 2 | 98.2 at 130K depth | 136.8 | 1.39x | n/r | source-code prompt, 256 out | ~Dec 4-8 | [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp) |
| 3 | RTX 3090 24GB | llama.cpp b12974 | UD-IQ4_XS, q4_0 KV | launch | 2 | 38.0 at 262K depth | 76.2 | 2.01x | n/r | source-code prompt | ~Dec 4-8 | [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp) |
| 4 | RTX 5090 Laptop 24GB | llama.cpp master de96f03 (Dec 8), `-bs` both arms | UD-IQ4_XS | (not stated) | 2 | 146.8 | 241.4 | +64% | 0.81 | greedy chat, 131K window | Dec 8 | [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp) |
| 5 | RTX 5090 Laptop 24GB | llama.cpp b13005 | UD-IQ4_XS | (not stated) | 2 | 137.4 | 218.5 | +59% | n/r | greedy chat | Dec 5-6 | [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp) |
| 6 | Radeon 8060S (Strix Halo) 128GB | llama.cpp b13085 Vulkan | Q8_0 | (not stated) | 3 | 45.4 | 77.6 | +71% | 0.84 | greedy chat, 131K window | ~Dec 8-9 | [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp) |
| 7 | Strix Halo (same) | llama.cpp Vulkan | Q8_0 | (not stated) | 3 | 33.69 at 131K depth | 64.54 | 1.92x | 86-90% | long context | ~Dec 8-9 | [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp) |
| 8 | RTX 3090 24GB | llama-server | UD-Q4_K_M | launch, built-in | 3 | 122.1 short / 118.2 long | 101.7 / 116.2 | 0.83x / 0.98x (slower) | 33% / 45% | 512-out short prompt; 4K-in long prompt; temp 0 | Dec 4 | [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/) |
| 9 | RTX 3090 24GB | llama-server b13012 | UD-Q4_K_M | Dec 7, built-in | 3 | 122.4 / 118.5 | 106.0 / 119.3 | 0.87x / 1.01x | 36-38% / 48-57% | same | Dec 7 | [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/) |
| 10 | RTX 3090 24GB | llama-server b13012 | UD-Q4_K_M | Dec 7, built-in | 2 | 122.4 / 118.5 | 120.1 / 133.3 | 0.98x / 1.12x | 49-50% / 62-66% | same | Dec 7 | [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/) |
| 11 | RTX 3090 24GB | llama-server b13012 | UD-Q4_K_M + separate Q8_0 head (`-md`) | Dec 7 | 3 | 122.4 / 118.5 | 107.9 / 127.6 | 0.88x / 1.08x | same as above | same | Dec 7 | [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/) |
| 12 | Unnamed 48GB GPU (~18GB used) | llama.cpp server | 3-bit GGUF (RCQ/GSQ) | launch (pre-update, published Dec 7) | up to 3 | ~112 | ~116 | ~+4% | n/r | standard coding prompt | Dec 7 | [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf) |
| 13 | same | same | same | same | up to 3 | ~110 | ~149 | ~+35% | ~59% (2.76 tok/step) | 3,000-token repetitive JSON | Dec 7 | [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf) |
| 14 | NVIDIA B200 | llama.cpp (Unsloth test) | UD-Q4_K_XL | launch, built-in | 3 | 146.6 | 192.1 | 1.31x | 2.51 tok/step | 13 mixed requests | Dec 8 (reported) | [pasqualepillitteri.it summary of Unsloth](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update) |
| 15 | NVIDIA B200 | llama.cpp | UD-Q4_K_XL | Dec 7, built-in | 3 | 146.6 | 220.8 | 1.51x | 3.07 tok/step | same | Dec 8 | [same](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update) |
| 16 | NVIDIA B200 | llama.cpp | UD-Q4_K_XL + separate Q8_0 head | launch | 3 | 146.6 | 196.0 | 1.34x | n/r | same | Dec 8 | [same](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update) |
| 17 | NVIDIA B200 | llama.cpp | UD-Q4_K_XL + separate Q8_0 head | Dec 7 | 3 | 146.6 | 237.9 | 1.63x | n/r | same | Dec 8 | [same](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update) |
| 18 | DGX Spark (GB10, 121.6 GiB unified) | vLLM 0.1.dev26393 | likely FP8 (not named for sweep) | launch | 1 | 30.6 (1 stream) / 88.8 (4 streams) | ~41-43 / ~101-106 | +34-41% / +14-19% (computed) | mean accept len 1.71-1.73 | quick bench | ~Dec 3-5 | [tonyd2wild DGX Spark repo](https://github.com/tonyd2wild/Qwen4-35B-A3B-DGX-Spark) |
| 19 | DGX Spark (GB10) | vLLM | same | launch | 3 (vLLM recipe default) | 30.6 / 88.8 | 35.0 / 81.5 | +14% / -8% (computed) | accept len 1.9-2.3; per-pos 0.70/0.34/~0.1 | quick bench, 64K ctx (others 256K) | ~Dec 3-5 | [tonyd2wild](https://github.com/tonyd2wild/Qwen4-35B-A3B-DGX-Spark) |
| 20 | ASUS GX10 (DGX Spark family) | not stated | not stated | launch to Dec 7 | n/r | 49.3 (old MTP) | 52.4 (new MTP) | +6.3% old-to-new | n/r | n/r | ~Dec 7-8 | Qwen HF discussion #114, via [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update) |
| 21 | 2x RTX 3090 (TP2, 280 W) | vLLM 0.1.dev26393 | W4A16 (INT4 experts) | not stated | 1 vs 2 | 180 prose / 203 code (MTP=1, no MTP-off run) | 303 / 382 (MTP k=2) | +68% / +88% vs MTP=1 (computed) | n/r | greedy, 1 stream | ~Dec 5 | [lulakien/qwen4-35b-a3b-2x3090](https://github.com/lulakien/qwen4-35b-a3b-2x3090) |
| 22 | 2x RTX 4090 (TP2) | vLLM | n/r | n/r | 3 | 392.6 (MTP off, 4 streams aggr.) | 255.0 | -35% (computed) | n/r | 4 concurrent streams | n/r | search snippet only, original page not fetched (unverified) |
| 23 | EVO-X2 (Ryzen AI Max+ 395, Strix Halo) | llama.cpp b12973 Vulkan | Q8_0 | launch | 1 | 40.28 | 53.48 | +33% (computed) | 86% | BST code task, thinking off | Dec 4 (upd. Dec 7) | [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test) |
| 24 | EVO-X2 | same | Q8_0 | launch | 2 | 40.28 | 54.71 | +36% (computed) | 64% | BST, thinking off | same | [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test) |
| 25 | EVO-X2 | same | Q8_0 | launch | 3 | 40.28 | 49.90 | +24% (computed) | 48% | BST, thinking off | same | [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test) |
| 26 | EVO-X2 | same | Q8_0 | launch | 1 / 2 / 3 | 40.33 | 47.17 / 43.00 / 35.42 | +17% / +7% / -12% (computed) | 58% / 34% / 22% | Japanese persona chat, turn 1 | same | [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test) |
| 27 | EVO-X2 | same | Q4_K_M | launch | 2 | 49.5-51.1 | 68.4-72.4 | ~+40% (computed) | n/r | BST | same | [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test) |
| 28 | EVO-X2 | same | Q4_K_M | launch | 2 | 50.4-50.7 | 50.3-64.0 | ~0% to +26% | dipped to ~30% | Japanese persona chat | same | [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test) |
| 29 | Apple M1 Max | llama.cpp b12973 Metal | Q8_0 | launch | 1 | 41.4 | 52.7 | +27% (computed) | 97% | BBS task, thinking off | same | [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test) |
| 30 | Apple M1 Max | same | Q8_0 | launch | 2 / 3 | 41.4 | 51.6 / 49.2 | +25% / +19% (computed) | 79% / 61% | BBS, thinking off | same | [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test) |
| 31 | Apple M1 Max | same | Q8_0 | launch | 1 / 2 / 3 | 42.0 | 49.6 / 49.0 / 48.2 | +18% / +17% / +15% (computed) | 84% / 73% / 58% | BST, thinking off | same | [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test) |
| 32 | Apple M4 16GB (partial SSD streaming) | llama.cpp main fb8774a | UD-IQ1_S (~21GB) | launch, built-in | 3 | 32.2 code / 29.6 JP notes | 38.2 / 27.8 | +19% / -6% (computed) | 2.57 tok/step (code) | temp 0, 200 out, 8K ctx, 1 run | Dec 8 | [note.com hacklog_stealth](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en) |
| 33 | Apple M4 16GB | same | UD-IQ1_S | Dec 7, replaced in GGUF | 3 | 32.2 / 32.0 calc / 29.6 / 31.0 transl. | 51.6 / 52.5 / 26.5 / 30.6 | +60% / +64% / -10% / -1% (computed) | 3.57 (code), 3.69 (calc) tok/step; JP 35-52% | same | Dec 8 | [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en) |
| 34 | Apple M4 16GB | same | UD-IQ1_S + separate new MTP file | Dec 7, separate | 3 | 32.2 / 29.6 | 35.7 / 21.4 | +11% / -28% (computed) | similar to replacement | same | Dec 8 | [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en) |
| 35 | Apple M4 16GB | same | UD-IQ1_S | Dec 7, replaced | 2 | 32.2 / 32.0 / 29.6 / 31.0 | 38.0 / 47.6 / 31.7 / 26.9 | +18% / +49% / +7% / -13% (computed) | n/r | same | Dec 8 | [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en) |
| 36 | Apple M5 Pro 64GB | llama.cpp b12973 | Q4_K_M | stock (launch) vs community fine-tuned head | 3 | no MTP-off run | stock 48.8 / 45.0; tuned 57.9 / 57.3 | tuned vs stock +19-27% | 0.513 stock / 0.747 tuned | 60 held-out agent turns, greedy | n/r (~Dec 4-7) | [wolfiesch HF card](https://huggingface.co/wolfiesch/Qwen4-35B-A3B-mtp-tuned-GGUF) |
| 37 | 2x RTX 4080 16GB + RTX 3090 (layer split) | Strata 0.1.74 | UD-Q6_K_XL, 1M ctx | Dec 7 sidecar | 4 | 150.2 / 150.4 | 172.5 / 181.2 | ~+21% | n/r | median of 5 x 400-token answers | Dec 8 | [Strata issue #8721](https://github.com/Niko1221/Strata/issues/8721) |
| 38 | Colab L4 24GB | llama.cpp | UD-IQ4_XS | Dec 7 | n/r | n/r | n/r | +34-46% | n/r | n/r | Dec 9 | comment in [Strata issue #8721](https://github.com/Niko1221/Strata/issues/8721) (no raw numbers) |

n/r = not reported.

Rows with MTP on but no MTP-off baseline (cannot compute a gain, useful only as absolute numbers):
- Apple M5 Max 32c 36GB, oMLX, oQ4e-mtp: 152.1 TG tok/s at 32K, ~133.5 at 1K. M4 Max 40c: 101.2 at 32K, 123.5 at 1K. M3 Max 40c: 86.9 at 64K. M5 Ultra, oQ8e-mtp: 126.9 at 1K. Community-submitted; no MTP-off pair. — [oMLX M5 Max](https://omlx.ai/benchmarks/performance/ynu0n3u3), [oMLX M4 Max](https://omlx.ai/benchmarks/performance/heki2bls), [oMLX M3 Max](https://omlx.ai/benchmarks/performance/swaqykvc), [oMLX M5 Ultra](https://omlx.ai/benchmarks/performance/2vk5k72c)
- AMD Radeon AI PRO R9700, iqr-v4-MTP quant: up to 203.3 tok/s, mean 198.6 over 4 runs; no MTP-off pair. — [llm-bench.io](https://llm-bench.io/models/qwen4-35b-a3b-iqr-v4-mtp)
- RTX 5070 Ti 16GB + 64GB DDR5, llama.cpp, UD-Q4_K_XL, 256K ctx, MTP on: 45 tok/s (community roundup, single user, no MTP-off pair). Strata on 5070 Ti, UD-IQ4_XS: 200-240 tok/s to 150K ctx (agentic coding, unclear MTP config). — [HF discussion #36](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/36) and search-result summary (roundup page not fetched; unverified)

## NVIDIA consumer GPUs (24 GB, 16 GB, 12 GB, 8 GB)

### Takeaway
On 24 GB cards with the whole model in VRAM, measured MTP gains range from a slowdown (0.83x) to +64%, depending heavily on draft depth, build, and prompt. The best-documented result is +45% on an RTX 3090 at d=2 and +59-64% on an RTX 5090 Laptop. No controlled MTP-on vs MTP-off measurement exists for 16 GB, 12 GB, or 8 GB cards; only anecdotal old-vs-new-weight numbers.

### Cited Findings
- RTX 3090, UD-IQ4_XS, llama.cpp b12974, d=2: 122.3 to 177.7 tok/s (+45%), acceptance 0.80, mean of 2 runs. — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- Same card, gain grows with context depth: 1.36x at 1K, 1.38x at 32K, 1.39x at 130K (f16 KV); with q4_0 KV 1.21x at 1K, 1.88x at 130K, 2.01x at 262K. — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- RTX 5090 Laptop 24GB: 137.4 to 218.5 (+59%) on b13005; 146.8 to 241.4 (+64%) on master de96f03 with `-bs` on both arms. The `-bs` flag alone adds 5-6%. — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- The sudoingX author warns that speculative decoding is a single-stream speedup; a baseline measured with more parallel slots reads low and inflates the gain. — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- Contradicting result: RTX 3090, UD-Q4_K_M, llama-server, d=3 with launch weights gave 0.83x on short prompts and 0.98x on long prompts (acceptance 33% / 45%). With Dec 7 weights at d=2 it reached 0.98x short and 1.12x long. — [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/)
- Unnamed 48GB card, 3-bit GGUF: +4% on a coding prompt, +35% on a long repetitive JSON task. — [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf)
- 2x RTX 3090 vLLM TP2: MTP k=2 gave 303 / 382 tok/s (prose / code) vs 180 / 203 for MTP=1; no MTP-off arm. — [lulakien](https://github.com/lulakien/qwen4-35b-a3b-2x3090)
- RTX 3060 12GB (PCIe 3.0, 32GB RAM), UD-Q4_K_M, `-ncmoe 24`: 33.7 tok/s at d=0 without MTP; `-ncmoe 40`: 24.8 tok/s. MTP on this card was "not tried". — [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/)
- Self-reported Reddit users, old vs new MTP weights (not MTP off vs on): 8GB RTX 3070 Ti 60-70 to 90-100 tok/s; 12GB RTX 4070 94.5 to 102 tok/s (~8%); RTX 5070 Ti + 4070 Ti 200 to 265 tok/s peak. Backends and quants not given. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- RTX 5070 Ti 16GB + 64GB DDR5, llama.cpp, UD-Q4_K_XL, 256K ctx, with MTP: 45 tok/s; a 5070 Ti with ~12GB usable VRAM got 33 tok/s. No MTP-off pair. — search-result summary of a community roundup and [HF discussion #36](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/36) (unverified)

### Inferences
- Draft depth and build version matter more than the GPU. Rows 1 and 8 use the same card and similar quants but differ by +45% vs -17%. Likely causes: d=2 vs d=3, IQ4_XS vs Q4_K_M, newer builds, and different prompts.
- The 3060 baseline (33.7 tok/s at `-ncmoe 24`) shows the decode speed a 12 GB card reaches before MTP. Whether MTP helps on it is unmeasured.

### Gaps
- No MTP-on vs MTP-off measurement found for RTX 4090, desktop RTX 5090, RTX 4060 Ti 16GB, RTX 5070 Ti, RTX 5080, or any 8 GB card.
- The Reddit 8GB/12GB numbers compare old vs new MTP weights, not MTP vs none, and come without configs.

## NVIDIA datacenter (H100 / H200 / B200) and DGX Spark

### Takeaway
The only datacenter on/off figures are Unsloth's llama.cpp runs on a B200: 1.31x (launch weights) to 1.51x (Dec 7 weights) with the built-in head, up to 1.63x with a separate Q8_0 head. No H100 vLLM/SGLang on/off tok/s measurement was found. On DGX Spark (vLLM), MTP=1 gave +34-41% single stream, but the vLLM recipe's MTP=3 was slower than no MTP at 4 streams.

### Cited Findings
- B200, llama.cpp, UD-Q4_K_XL, d=3, 13 mixed requests: baseline 146.6; launch built-in 192.1 (1.31x); Dec 7 built-in 220.8 (1.51x); launch separate Q8_0 196.0 (1.34x); Dec 7 separate Q8_0 237.9 (1.63x). — [pasqualepillitteri.it (Unsloth figures)](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Conflict: the note.com article cites Unsloth's B200 numbers as 196.0 to 237.9 "official" and 220.8 for the separate file. That differs from the per-config mapping above. — [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en); the [Dec 7 weights search summary](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update) also notes the conflicting tok/s figures.
- InsiderLLM cites Unsloth B200 as 1.51x (built-in) and 1.63x (Q8_0 head), matching the pasqualepillitteri mapping. — [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/)
- vLLM day-0 blog: with 3-token MTP, about 2.25 tokens accepted per step at 1 request. No on/off tok/s pair in the summary. — [vLLM blog](https://vllm.ai/blog/2026-12-04-qwen4-35b-a3b)
- vLLM recipe uses FP8 weights and `num_speculative_tokens: 3`; the HF blog serves BF16 on one H200 with 2 MTP draft tokens. — [vLLM recipes](https://recipes.vllm.ai/Qwen/Qwen4-35B-A3B), [HF blog](https://huggingface.co/blog/qwen4)
- MindStudio cites "official" MTP gains of 1.1x-1.3x on an H200 but did not measure them. — [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf)
- ISTA-DASLab, short H200 test: 0.9x to 1.5x vs no speculation. — via [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- DGX Spark (GB10), vLLM: MTP off 30.6 (1 stream) / 88.8 (4 streams); MTP=1 ~41-43 / ~101-106; MTP=3 35.0 / 81.5. Per-position acceptance at MTP=3 is ~0.70 / 0.34 / ~0.1. The author says MTP=3 is wrong for bandwidth-bound GB10. — [tonyd2wild](https://github.com/tonyd2wild/Qwen4-35B-A3B-DGX-Spark)
- ASUS GX10: old to new MTP 49.3 to 52.4 tok/s (+6.3%); time to first response 309 to 178 ms. — Qwen HF discussion #114 via [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)

### Inferences
- In multi-stream serving, deeper drafts waste compute. The Spark 4-stream result (MTP=3 below MTP off) matches the general rule that speculative gains shrink as batch size grows.

### Gaps
- No H100 measurement. No SGLang measurement. No B200 vLLM on/off throughput. An "Unbound" fine-tune model card has H200 figures, but it is a third-party fine-tune with unusual claims and was not used.

## AMD (Strix Halo, RX 7900 XT/XTX, ROCm vs Vulkan)

### Takeaway
Strix Halo on Vulkan shows strong gains: +33-36% (d=1/2, code task, Q8_0) in one test and +71% (d=3, Q8_0) in another, rising to ~1.9x at 128K+ context. Chat-style Japanese prompts gained far less and lost speed at d=3. No ROCm vs Vulkan MTP comparison and no RX 7900 XTX on/off pair were found.

### Cited Findings
- Radeon 8060S (Strix Halo) 128GB, Vulkan b13085, Q8_0, d=3: 45.4 to 77.6 (+71%), acceptance 0.84. Depth sweep d1-d5: 61.7 / 71.9 / 74.8 / 73.8 / 72.8 (d=3 best). Context sweep: 1K 1.65x, 131K 1.92x, 262K 1.88x, 1M 2.30x (author says the 1M figure is flattering, 98% acceptance). `-bs` made no difference on Vulkan. — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- EVO-X2 (Ryzen AI Max+ 395), Vulkan b12973, Q8_0: baseline ~40.3 tok/s; d=1 53.48, d=2 54.71, d=3 49.90 on a BST code task. Japanese persona chat: d=1 47.17, d=2 43.00, d=3 35.42 vs 40.33 baseline. Single runs. — [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test)
- EVO-X2 Q4_K_M, d=2: 49.5-51.1 to 68.4-72.4 (BST); persona chat 50.4-50.7 to 50.3-64.0. — [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test)
- Radeon RX 7900 XT, Strata engine: old to new MTP 98 to 111 tok/s. Not an MTP-off comparison. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Radeon AI PRO R9700, iqr-v4-MTP: mean 198.6 tok/s, no baseline. — [llm-bench.io](https://llm-bench.io/models/qwen4-35b-a3b-iqr-v4-mtp)

### Inferences
- Two independent Strix Halo sources agree that MTP helps on code-like prompts. The size differs (+33-36% vs +71%) across builds b12973 vs b13085 and across workloads.

### Gaps
- No ROCm MTP data. No RX 7900 XTX MTP-on vs MTP-off data.

## Apple Silicon (llama.cpp Metal and MLX)

### Takeaway
On llama.cpp Metal, the M1 Max gained +15-27% (best at d=1). A 16GB M4 that streams part of the model from SSD went from 32 to 52 tok/s on code with the Dec 7 weights (+60%), but lost speed on Japanese text. No MLX MTP-on vs MTP-off pair was found. Qwen's own claim is about +22% on an Apple M5 at Q4.

### Cited Findings
- M1 Max, Metal b12973, Q8_0, thinking off: baseline 41-42 tok/s; d=1 49.6-52.7; d=2 49.0-51.6; d=3 44.4-49.2. Acceptance falls from 84-97% (d=1) to 50-61% (d=3). — [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test)
- M4 16GB, llama.cpp fb8774a, UD-IQ1_S (~21GB, ~11GB read from SSD): no MTP 32.2 (code); launch MTP d=3 38.2; Dec 7 MTP replaced in GGUF d=3 51.6; Dec 7 MTP as separate file 35.7. Japanese notes: 29.6 baseline, 26.5 with new MTP d=3. One run per prompt. — [note.com hacklog_stealth](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- The note.com author attributes the separate-file failure to the extra ~2GB file pushing more weights out of the 16GB memory. — [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- M5 Pro 64GB, llama.cpp b12973, Q4_K_M, d=3: stock MTP 48.8 / 45.0, community-tuned head 57.9 / 57.3 (+19-27%); no MTP-off run. Two stock runs differed by 8%. — [wolfiesch](https://huggingface.co/wolfiesch/Qwen4-35B-A3B-mtp-tuned-GGUF)
- Qwen-reported ~22% faster generation with MTP on Apple M5 at Q4 (vendor figure, hardware details not given). — [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/), [AlphaSignal](https://alphasignal.ai/news/alibaba-s-qwen4-35b-a3b-brings-1m-token-multimodal-ai-to-local-devices)
- oMLX MTP-on numbers (no baseline): M5 Max 133.5 (1K) / 152.1 (32K); M4 Max 123.5 / 101.2; M3 Max 86.9 at 64K. — [oMLX](https://omlx.ai/benchmarks/performance/ynu0n3u3)
- mlx-community oQ4e-mtp was updated on 2026-12-07 with the new MTP weights; the card states "MTP decoding is faster" with no numbers. — [HF mlx-community](https://huggingface.co/mlx-community/Qwen4-35B-A3B-oQ4e-mtp)
- A search snippet attributes 1.30x at d=1 on an M5 Max (and 1.28x RTX 5090, 1.29x "RTX Spark") to Unsloth. The Unsloth MTP docs page fetched had no Qwen4 tok/s numbers. — unverified; [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp)

### Gaps
- No MLX or oMLX MTP-off vs MTP-on pair. No M2/M3 Ultra data.

## CPU-only

### Takeaway
No measured CPU-only MTP result for Qwen4-35B-A3B was found.

### Cited Findings
- Search found only bandwidth projections and Qwen3.5-35B-A3B CPU numbers (5.6-7.5 tok/s, no MTP), not Qwen4 MTP results. — [llama.cpp issue #19480](https://github.com/ggml-org/llama.cpp/issues/19480), [Ampere community](https://community.amperecomputing.com/t/qwen3-5-35b-a3b-benchmarks-on-ampereone/3336)
- A Towards AI post claims Qwen4 reaches 104 tok/s on a 2014 Xeon with the Strata engine. It was not fetched; MTP config is unknown. — [Towards AI](https://pub.towardsai.net/qwen4-on-a-2014-xeon-reaches-104-tokens-per-second-strata-against-llama-cpp-ddd9c08c1a5d) (unverified)

### Gaps
- CPU-only MTP on/off for Qwen4 is unmeasured in found sources.

## MTP with partial CPU offload (`--n-cpu-moe`), relevant to 16 GB Windows PCs

### Takeaway
No source measured Qwen4 MTP on vs off at a fixed `--n-cpu-moe` value. The closest evidence is mixed. A 16GB M4 streaming weights from SSD got +60% on code with the replaced Dec 7 head, but lost speed when the head was a separate file. Qwen3.6-era tests on a 16GB RTX 5080 found MTP did not help with expert offload. Unsloth advises d=1 when experts spill to CPU.

### Cited Findings
- No-MTP offload baselines on a 24GB card at 1M context, q4_0 KV: `--n-cpu-moe 16` gives 63.3 tok/s at 1K vs 117.6 all-GPU; 30.6 at 256K; 11.6 at 1M. MTP was off for these runs. — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- RTX 3060 12GB, `-ncmoe 24`: 33.7 tok/s; `-ncmoe 40`: 24.8 tok/s; MTP not tried. — [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/)
- Unsloth recommends starting at d=2 and trying d=1 "when experts spill to CPU". Its greedy acceptance figures: ~89% at d=1, 68% at d=2, 48-51% at d=3. The MTP head adds 0.49-1.72 GB depending on quant. — [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp)
- M4 16GB with ~11GB streamed from SSD: built-in Dec 7 head gave 32.2 to 51.6 tok/s (code); a separate 2GB MTP file gave only 35.7, likely because it pushed more weights out of memory. — [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- Pasqualepillitteri summary: MTP needs spare memory; if memory is already tight, turning it on can make generation slower. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Qwen3.6-35B (not Qwen4) on an RTX 5080 16GB at 128K: MTP (~79% acceptance) did not offset per-step cost with offload; MTP and no-MTP converged at ~56 tok/s. Rule of thumb from that post: "MTP helps when your model fits on GPU." — [prismix.dev](https://prismix.dev/news/bbae108ff75d) (search snippet, predecessor model)
- Another Qwen3.6 16GB test: MTP gave ~67% on the 27B dense model, but for the 35B MoE the author said the MTP head plus buffers were too large for 16GB. — [dev.to rosgluk](https://dev.to/rosgluk/qwen-36-27b-and-35b-mtp-vs-standard-on-16gb-gpu-42jd) (search snippet, predecessor model)
- Self-reported 8GB RTX 3070 Ti and 12GB RTX 4070 users saw old-to-new MTP gains (60-70 to 90-100; 94.5 to 102). This implies MTP was usable with offload on those cards, but no MTP-off baseline is given. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)

### Inferences
- When MoE experts live in system RAM, each verify step still reads the experts that the drafted tokens route to. More drafted tokens touch more distinct experts, so verify cost rises faster than on full-GPU runs. This favours d=1 and the built-in head over a separate file. This is a mechanism inference, not a measurement.
- For a 16 GB Windows PC, the only safe conclusion is to A/B test d=0/1/2 at the chosen `--n-cpu-moe`.

### Gaps
- No Qwen4 measurement of MTP on vs off with `--n-cpu-moe` > 0 on any NVIDIA card.

## Before vs after the 2026-12-07 MTP weight replacement

### Takeaway
Yes, measured differences exist. The update raised later-position acceptance (2nd draft 49% to 68%, 3rd 16% to 54% on B200), so d=3 benefits most. Reported gains: B200 1.31x to 1.51x; M4 16GB code 38.2 to 51.6 tok/s; Strata +6-13%; GX10 +6.3%; RTX 3090 d=3 0.83x to 0.87x (still slower than no MTP). Some users saw no gain or a slowdown.

### Cited Findings
- The update changed only the MTP module: the last three safetensors shards (00031-00033), ~9.1 GB. Unsloth repacked all GGUF quants. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update), [X post](https://x.com/QwenAIFans/status/2129961186972352882)
- B200 (Unsloth): accepted tokens per step 2.51 to 3.07; per-position acceptance 0.87/0.49/0.16 to 0.85/0.68/0.54. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update), [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- Strata engine, old to new: RTX PRO 6000 385 to 414; RTX 5090 Laptop 389 to 418; RX 7900 XT 98 to 111 (+6-13%). — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- RTX 5090 user, mtp:3: ~521 to ~572 tok/s (search snippet, not verified). — [Dec 7 weights search summary](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Strata issue: "we measured +21% decode" after repinning to new weights (vs MTP off, 150.2 to ~177). — [Strata #8721](https://github.com/Niko1221/Strata/issues/8721)
- RTX 3090, d=3 built-in: 0.83x/0.98x (launch) vs 0.87x/1.01x (Dec 7); d=2 with Dec 7 weights 0.98x/1.12x. Acceptance rose from 33%/45% to 36-38%/48-57%. — [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/)
- Negative reports: some Unsloth quant users did better with the old layer; an RTX 3090 on ISTA-DASLab files saw no speedup. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Qwen published no speed figures for the update. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Revision hashes for the update differ across sources; verify before pinning. — search summary; see also [NInferno issue #1438](https://github.com/Brontir/NInferno/issues/1438)

### Gaps
- Most "before" sources (sudoingX, lilting.ch, MindStudio) do not state which MTP weights they used. Rows dated Dec 8+ might use either.

## Effect of draft depth 1 / 2 / 3

### Takeaway
There is no single best depth. d=2 was best on RTX 3090 and RTX 5090 Laptop (IQ4_XS). d=3 was best on Strix Halo Vulkan Q8_0 (sudoingX) and on M4 16GB code with new weights. d=1 was best on M1 Max, on EVO-X2 chat, and on DGX Spark vLLM. d=3 with launch weights was often the slowest, sometimes below baseline.

### Cited Findings
- RTX 3090: d1 160.6 / d2 177.7 / d3 172.0 / d4 165.3. RTX 5090 Laptop b13005: 186.4 / 221.6 / 211.3 / 206.0. Strix Halo Vulkan: 61.7 / 71.9 / 74.8 / 73.8 / 72.8 (d1-d5). — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- EVO-X2 and M1 Max: d=3 was slowest on both machines; d=1 and d=2 could not be cleanly separated because thinking-mode output varies. — [lilting.ch](https://lilting.ch/en/articles/qwen4-35b-a3b-evo-x2-m1max-test)
- RTX 3090 Q4_K_M, Dec 7 weights: d=2 beat d=3 (120.1 vs 106.0 short; 133.3 vs 119.3 long). — [InsiderLLM](https://insiderllm.com/guides/qwen-4-35b-a3b-rtx-3090-3060/)
- M4 16GB, Dec 7 weights: d=3 beat d=2 on code (51.6 vs 38.0) and calc (52.5 vs 47.6); d=2 beat d=3 on Japanese notes (31.7 vs 26.5). — [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- DGX Spark vLLM: MTP=1 ~41-43 vs MTP=3 35.0 (single stream). — [tonyd2wild](https://github.com/tonyd2wild/Qwen4-35B-A3B-DGX-Spark)
- Strata multi-GPU: depths 4/5/6 within noise (171.9 / 171.1 / 171.4). — [Strata #8721](https://github.com/Niko1221/Strata/issues/8721)
- Unsloth greedy acceptance: ~89% (d1), 68% (d2), 48-51% (d3); recommends d=2 to start. — [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp)

### Inferences
- The Dec 7 update lifted 3rd-position acceptance from 0.16 to 0.54 (B200), so pre-update depth results probably understate d=3. Depth sweeps from before Dec 7 may not hold now.
- Bandwidth-bound or memory-tight systems (GB10, offload) favour d=1; compute-rich full-VRAM GPUs favour d=2-3.

### Gaps
- No controlled d=1/2/3 sweep repeated before and after the Dec 7 update on the same hardware.
