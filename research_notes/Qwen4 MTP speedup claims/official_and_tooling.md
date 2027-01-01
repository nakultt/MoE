# Qwen4-35B-A3B MTP: official and tooling releases (as of 2026-12-09)

Research date: 2026-12-09. Fifteen web searches and fetches. Many "dates" below come from secondary write-ups, because primary pages often show only relative dates such as "2 days ago". Each claim is labelled **OFFICIAL** (Qwen or the tool vendor) or **COMMUNITY** (third-party measurement or blog).

## 1. Qwen's official MTP release and the December 7 MTP weight replacement

### Takeaway
The model shipped about 2026-12-04 with a built-in 1-layer, "2B" MTP module. On 2026-12-07 Qwen replaced only the MTP weights to raise speculative acceptance. The main weights did not change, and Qwen published no speed numbers. Unsloth's data shows the gain comes from much higher acceptance at draft positions 2 and 3.

### Cited Findings
- OFFICIAL: The model card lists 35B total parameters (3B active), 20B of n-gram embedding, and "2B MTP". It describes MTP as "1 layer, trained with multi-steps." — [Qwen/Qwen4-35B-A3B model card](https://huggingface.co/Qwen/Qwen4-35B-A3B)
- OFFICIAL: The card note dated "2026/12/07" says the MTP module "has been updated to improve generation speed". It says the main weights are unchanged, so output quality is unaffected. It gives no speed figures and recommends only "the latest framework versions". — [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B)
- The card has no MTP-specific serving flags. It links out to the SGLang cookbook, the vLLM recipe, the TokenSpeed recipe and a llama.cpp blog. — [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B)
- COMMUNITY: Qwen made two commits titled "Update MTP weights (1207)", reported in an article dated about 2026-12-08:
  - The 2026-12-07 commit replaced the last 3 of 33 safetensors shards, about 9.75 GB for BF16.
  - The official FP8 repo needs about 8.14 GB re-downloaded.
  - The 2026-12-08 commit edited only the card text.
  - The release was about 3 days earlier, around 2026-12-04.
  — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- COMMUNITY: State of each repo as of 2026-12-08, from the same article:
  - Unsloth GGUF updates through `graft_mtp.py`, which downloads 0.5–0.9 GB.
  - ISTA-DASLab GGUF updates through `patch_mtp.py`, about 0.49 GB.
  - Strata v0.2.29 (2026-12-08) updates automatically.
  - Unsloth 4-bit MLX ships `model-mtp.safetensors`, 0.54 GB.
  - ggml-org updated its three files on the evening of 2026-12-07.
  - LM Studio Community, bartowski, mlx-community and Ollama were not updated; their files are dated 2026-12-04.
  — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- VENDOR (Unsloth), old vs. updated (Dec 7) MTP:
  - Setup: 1x B200, llama.cpp, UD-Q4_K_XL, 13 prompts (chat, code, math, 8K context), greedy decoding, 384 tokens, 3 draft tokens.
  - Baseline without MTP: 146.6 tok/s.
  - Built-in MTP: 192.1 tok/s (1.31x) before, 220.8 tok/s (1.51x) after.
  - Separate Q8_0 MTP file: 196.0 tok/s (1.34x) before, 237.9 tok/s (1.63x) after.
  - Per-position acceptance went from 0.87/0.49/0.16 to 0.85/0.68/0.54.
  - Mean accepted length went from 2.51 to 3.07, and is about 3.07 across UD-IQ1_S, UD-IQ2_M, UD-Q2_K_XL and UD-Q4_K_XL.
  — [unsloth MTP/README.md](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/blob/main/MTP/README.md)
- COMMUNITY, results after the update:
  - Strata saw +6–13% on 6 requests: 385 to 414 tok/s on an RTX PRO 6000, and 98 to 111 tok/s on an RX 7900 XT. Its DFlash2 draft was still faster, 487 vs. 412 tok/s.
  - An ASUS GX10 report (HF discussion #114) saw +6.3%, from 49.3 to 52.4 tok/s, and TTFT fell from 309 to 178 ms.
  - r/LocalLLaMA results were mixed: 60–70 to 90–100 tok/s on a 3070 Ti 8 GB, and no gain on an RTX 3090 with ISTA-DASLab files.
  — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)

### Inferences
- The December 7 change targets multi-step drafting: acceptance at position 3 more than tripled. It mainly helps `--spec-draft-n-max` / `num_speculative_tokens` of 2 or more. It does little for 1-token drafting.
- Strata reports 6–13% while Unsloth reports 1.5–1.6x. The gap is likely due to workload and baseline differences (greedy decoding vs. real requests, and engine), so speedup is very workload-dependent.

### Gaps
- No Qwen blog post or GitHub release notes for the MTP update were found. The commit hashes and the exact shard filenames were not verified first-hand.
- No official Qwen speedup number exists for the old or the new MTP head.

## 2. llama.cpp: PRs, builds, flags, and embedded vs. separate MTP

### Takeaway
Generic MTP (`--spec-type draft-mtp`) landed in mainline in about May 2026 via PR #22673 (for Qwen3.6). Qwen4 architecture support came in PR #33626 "model: qwen4", merged 2026-12-03, first in build **b12969**. Enable MTP with `--spec-type draft-mtp --spec-draft-n-max 2`; 2 is the usual best value on NVIDIA. Unsloth GGUFs embed the MTP head. Optional standalone `mtp-*.gguf` files are also published and loaded with `-md`.

### Cited Findings
- PR #33626 "model: qwen4" was authored and merged by ngxson on 2026-12-03, as commit 74e7f44. It mirrors transformers PR #51678. The PR itself names no MTP flags and no build tag. — [llama.cpp PR #33626](https://github.com/ggml-org/llama.cpp/pull/33626)
- Generic MTP speculative decoding is PR #22673 by am17an. Native MTP was merged around May 16 (2026) for Qwen3.6. — [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp); [search result on PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)
- COMMUNITY (sudoingX), llama.cpp build timeline:
  - b12969 (2026-12-03) is the minimum, because older builds lack the qwen4 tokenizer and chat template.
  - b12974 (2026-12-04) and b13005 (2026-12-05) were used for test runs.
  - b13085 is the newest tag on 2026-12-08. It lacks CUDA fusion PR #33868, so building master `de96f03` (2026-12-08) is recommended; it is 3–4% faster.
  - Other PRs: #33682 (2026-12-07) makes the q8_0 KV cache use the f16 sparse kernel, with upstream measuring 67.91 to 121.93 tok/s at 131K depth on an RTX 5090 Laptop. CUDA kernel fusions #33707 and #33868 merged 2026-12-06 to 12-08.
  — [sudoingX/qwen4-35b-mtp](https://github.com/sudoingX/qwen4-35b-mtp)
- COMMUNITY: computingforgeeks tested build b12973 (1.1.0-dev, commit 59b716523). The `releases/latest` tag v1.1.0 (2026-11-26) predates Qwen4 and has no binaries, so use the numbered `bNNNNN` tags. — [computingforgeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- Flags:
  - MTP is off by default (`--spec-type none`).
  - Enable it with `--spec-type draft-mtp --spec-draft-n-max N`.
  - The old `--draft-max` flag is rejected by current llama.cpp.
  — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- VENDOR (Unsloth) recommended values:
  - Start at `--spec-draft-n-max 2`, test values 1–6, and try 1 when experts spill to CPU.
  - Other flags: `-fa on --jinja -c 32768 --load-mode mmap --lazy-mode on -ot per_layer_token_embd=CPU --temp 1.0 --top-p 0.95 --top-k 20 --min-p 0.0`.
  - Per-depth acceptance is about 89%, 68% and 48–51%.
  — [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp)
- VENDOR (Unsloth) MTP README: use n-max 2 or higher, because "the gain comes from draft tokens 2 and 3". — [unsloth MTP/README.md](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/blob/main/MTP/README.md)
- COMMUNITY: n-max 2 beat 3 on the RTX 3090 and the RTX 5090 Laptop. Strix Halo on Vulkan favoured 3 (77.6 vs. 72.9 tok/s). — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- Embedded vs. separate files:
  - Unsloth says "Every quant in this repo already has an MTP layer built in". The head sits in the first GGUF split, adds 0.49–1.72 GB depending on quant, and loads only when MTP is enabled.
  - Optional standalone files: `MTP/mtp-Qwen4-35B-A3B-{Q8_0,Q6_K,Q5_K,Q4_K,BF16}.gguf`, used as `-md MTP/mtp-Qwen4-35B-A3B-Q8_0.gguf --spec-type draft-mtp --spec-draft-n-max 2`.
  - `graft_mtp.py` patches existing files in place. It is sha256-gated and writes only if the input matches the previous release byte-for-byte.
  — [unsloth MTP/README.md](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/blob/main/MTP/README.md); [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp)
- COMMUNITY: The original ggml-org GGUFs (moved to a "-old" repo on 2026-12-04) needed an `-md` MTP sidecar. Their Q6_K had no sidecar, so `--spec-type draft-mtp` errored. — [computingforgeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- COMMUNITY: Skip Unsloth's separate Q8_0 MTP file, because it is "no faster" and uses more VRAM. This contradicts Unsloth's B200 table, which shows 1.63x for the separate file vs. 1.51x for the built-in head. — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp) vs. [unsloth README](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/blob/main/MTP/README.md)

#### Community llama.cpp measurements
- sudoingX, paired A/B tests with greedy decoding:
  - RTX 5090 Laptop (master de96f03 with `-bs`): 146.8 to 241.4 tok/s (+64%).
  - RTX 5090 Laptop (b13005): 137.4 to 218.5 tok/s (+59%).
  - RTX 3090 (b12974): 122.3 to 177.7 tok/s (+45%).
  - Strix Halo (Vulkan, n-max 3): 45.4 to 77.6 tok/s (+71%).
  - RTX 3090 with q4_0 cache at 262K depth: 38.0 to 76.2 tok/s (2.01x).
  - Strix Halo at 1M depth: 2.30x, though 98% acceptance flatters this.
  - The repo's "safe read" is about 1.9x at 128–256K depth.
  — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- computingforgeeks, RTX 4090, Q4_K_M, 32K context, b12973, run before the Dec 7 weights:
  - MTP off: 157.9 tok/s.
  - 1 draft: 177.7 tok/s (+13%, acceptance 0.77).
  - 2 drafts: 169.5 tok/s (acceptance 0.49).
  - 3 drafts: 166.9 tok/s (acceptance 0.43).
  — [computingforgeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)

### Inferences
- The computingforgeeks finding that 1 draft is best used the pre-Dec-7 head. Its acceptance pattern (0.77/0.49/0.43) matches the old head's weak positions 2 and 3. With the updated head, n-max 2–3 should now win; Unsloth and sudoingX both favour 2.
- The project memory mentions a "RuntimeNext b12973" runtime. b12973 is at or after b12969, so it has Qwen4 support. It also predates the Dec 6–8 CUDA fusions and PR #33682.

### Gaps
- No official ggml-org release-notes text for b12969 was fetched.
- No llama.cpp PR dedicated to "Qwen4 MTP" was found. Qwen4 appears to reuse the generic draft-mtp path, via an existing qwen4exp graph according to one secondary claim.
- Conflict: an evanwtf/local-llm issue says PR #27836 (qwen4exp MTP draft head, opened 2026-08-27) is still open and blocks Flash-Next MTP. A traictory article claims "llama.cpp v0.6.0" shipped Qwen4Exp MTP in October 2026. Neither was verified, and both concern the Qwen3.8-Flash-Next / qwen4exp model, not Qwen4-35B-A3B. — [evanwtf issue #280](https://github.com/evanwtf/local-llm/issues/280); [traictory](https://traictory.com/news/2026-10-07-llama-cpp-v0-6-0-mtp)

## 3. vLLM and SGLang

### Takeaway
Both engines had day-0 support around 2026-12-04, through `qwen4` Docker images or dev builds rather than tagged releases.
- vLLM uses `{"method":"mtp","num_speculative_tokens":3,...}` and needs vLLM 0.36.0+, which is unreleased, so use the nightly build.
- SGLang uses `--speculative-algorithm NEXTN` with 3 steps, top-k 1 and 4 draft tokens, from PR #55182 or the `lmsysorg/sglang:qwen4` image.
- Neither vendor published an MTP-on vs. MTP-off speedup ratio.

### Cited Findings
- OFFICIAL vLLM blog (2026-12-04): "Qwen4-35B-A3B on vLLM: Day-0 Support".
  - NVIDIA command: `--speculative-config '{"method":"mtp","num_speculative_tokens":3,"index_share_for_mtp_iteration":true}'`.
  - AMD MI350X/MI355X adds `"draft_lm_head_quantization":"fp8"`.
  - Images: `vllm/vllm-openai:qwen4` and `vllm/vllm-openai-rocm:qwen4`.
  - 1x B300 with FP8, 1 request: 514 output tok/s, P50 TPOT 1.91 ms, mean MTP acceptance 2.25 tokens per step.
  - 4 concurrent requests: 336 tok/s per request, P50 TPOT 2.81 ms.
  - No no-MTP baseline is given.
  - Optimizations: PR #58449 replays MTP draft steps 2–3 as one CUDA graph. PR #66792 adds a fused top-k/top-p sampling kernel before rejection sampling.
  — [vLLM blog](https://vllm.ai/blog/2026-12-04-qwen4-35b-a3b)
- OFFICIAL vLLM recipe:
  - Requires vLLM >= 0.36.0, described as "not released yet". Use nightly wheels from wheels.vllm.ai/nightly or the `vllm/vllm-openai:qwen4` image.
  - The Ascend 910B example omits `index_share_for_mtp_iteration`.
  - Known issue: the FlashInfer JIT build can time out on first start. Set `VLLM_ENGINE_READY_TIMEOUT_S=3600`.
  — [vLLM recipe](https://recipes.vllm.ai/Qwen/Qwen4-35B-A3B)
- OFFICIAL SGLang cookbook, MTP setup:
  - NVIDIA, DGX Spark, RTX PRO 6000/5090 and PPU use `--speculative-algorithm NEXTN` with 3 steps, top-k 1 and 4 draft tokens.
  - AMD MI350X/MI355X uses `--speculative-algorithm EAGLE` with the same 3/1/4 settings.
  - Build: from PR #55182, or the `lmsysorg/sglang:qwen4` or `lmsysorg/sglang-rocm:v0.5.23-rocm10-mi35x-Qwen4` images. No release version is given.
  — [SGLang cookbook mirror](https://lmsysorg.mintlify.app/cookbook/autoregressive/Qwen/Qwen4-35B-A3B.md)
- COMMUNITY: A Classmethod DGX Spark write-up used explicit flags from a PR dev build: `--speculative-algorithm NEXTN --speculative-num-steps 3 --speculative-eagle-topk 1 --speculative-num-draft-tokens 4`. — [Classmethod](https://dev.classmethod.jp/en/articles/dgx-spark-qwen4-35b-a3b-first-touch/) (search snippet only)
- OFFICIAL SGLang cookbook numbers, NVFP4, 8K in / 1K out, c=1, NEXTN 3/1/4:
  - RTX PRO 6000: 204.17 tok/s end-to-end, 400.91 tok/s median decode, accept length 3.49.
  - Desktop RTX 5090 with PLE in host RAM: 248.74 tok/s end-to-end, accept length 3.30.
  - No baseline is given. Synthetic prompts "often produced repetitive output", which may inflate acceptance.
  — [SGLang cookbook](https://lmsysorg.mintlify.app/cookbook/autoregressive/Qwen/Qwen4-35B-A3B.md)
- OFFICIAL SGLang alternative, DFlash2: draft model `RadixArk/Qwen4-35B-A3B-Dflash2` with block_size=8, `--speculative-draft-kv-cache-dtype bf16` and `--speculative-use-block-verification`. On an RTX PRO 6000 it reaches 320.3 tok/s at c=1 and 1,757.2 tok/s at c=32. — [SGLang cookbook](https://lmsysorg.mintlify.app/cookbook/autoregressive/Qwen/Qwen4-35B-A3B.md)

### Inferences
- The vLLM and SGLang numbers were probably measured with the pre-Dec-7 MTP head; the blog is dated 12-04. SGLang's accept length of 3.3–3.5 with 4 draft tokens is not comparable to vLLM's 2.25 with 3 draft tokens, because the prompts and sampling differ.

### Gaps
- No official MTP speedup ratio was found for vLLM or SGLang.
- No tagged SGLang release version was found.
- It is unknown whether either engine re-benchmarked after the Dec 7 weights.

## 4. Unsloth GGUF releases

### Takeaway
`unsloth/Qwen4-35B-A3B-GGUF` embeds MTP in every quant and also ships standalone MTP GGUFs plus `graft_mtp.py` for the Dec 7 update. Unsloth's headline numbers are 1.51x (built-in) and 1.63x (separate Q8_0) on a B200. The recommended setting is `--spec-draft-n-max 2`.

### Cited Findings
- File layout, B200 benchmark table and graft script: see Section 1 and Section 2. — [unsloth MTP/README.md](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/blob/main/MTP/README.md)
- Docs say MTP costs about 2 GB of extra RAM/VRAM, and gains are smaller on lower-bandwidth devices.
- Unsloth Desktop sets Speculative Decoding to "Auto", which uses the built-in draft head when it fits. The setting is under Advanced settings, Speed, Speculative Decoding.
- The docs' 1.4–2.2x and 160/240 tok/s figures refer to Qwen3.6, not Qwen4.
— [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp)
- A search snippet says the Unsloth Qwen4 page claims MTP allows "1.3x faster decoding on consumer devices". This was not verified by fetch. — [Unsloth Qwen4 docs](https://unsloth.ai/docs/models/qwen4)

### Gaps
- Unsloth's MTP README shows only relative dates; the commit "Add MTP benchmarks to README" is "2 days ago", which is about 2026-12-07.

## 5. Ollama and LM Studio

### Takeaway
- Ollama: Qwen4 needs **0.40.21+**. A community test shows MTP active by default with draft depth 4, which hurt badly on a 24 GB card. Its blobs had not received the Dec 7 MTP update as of 2026-12-08.
- LM Studio: the model page exists, but no confirmation of Qwen4 MTP support was found.

### Cited Findings
- COMMUNITY Ollama test (computingforgeeks, updated 2026-12-08):
  - The model manifest declares "requires 0.40.21". The Q4_K_M blob has the MTP head built in.
  - The default draft depth of 4 at 32K context spilled to CPU on an RTX 4090: 20.8–21.5 tok/s, vs. 137.9–146.4 with draft 0.
  - Best setting: `draft_num_predict` 2 with `num_ctx` 8192, giving 169.5–176.9 tok/s vs. 142.4–147.2 with MTP off.
  — [computingforgeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- No official Ollama changelog entry for Qwen4 MTP was found. Ollama's MTP support (PR #15980) was originally built for Gemma 4, according to an undated secondary article. A Softpedia changelog has suspicious version and date pairings. — [search results](https://www.softpedia.com/progChangelog/Ollama-Changelog-271275.html)
- LM Studio's page for `qwen/qwen4-35b-a3b`:
  - Source is lmstudio-community/Qwen4-35B-A3B-GGUF.
  - It lists "2B MTP" and a "Drafters" entry for RadixArk/Qwen4-35B-A3B-Dflash2.
  - It states no app or runtime version and gives no explicit MTP support statement.
  — [LM Studio model page](https://lmstudio.ai/models/qwen/qwen4-35b-a3b)
- As of 2026-12-08, the LM Studio Community and Ollama files were still dated 2026-12-04, so they had no Dec 7 MTP update. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)

### Gaps
- No LM Studio changelog or runtime version confirming draft-mtp for Qwen4 was found.
- No official Ollama release note for Qwen4 MTP was found.

## 6. Known bugs, regressions and caveats

### Takeaway
Most problems are workload sensitivity, VRAM and offload interactions, and stale files. Several llama.cpp draft-mtp bugs are documented for Qwen3.6 but none specifically for Qwen4.

### Cited Findings
- llama.cpp and Qwen4 (COMMUNITY, sudoingX):
  - MTP costs 6–10% of prefill speed, and its VRAM grows with the context window (776 MiB at 8K on a 3090).
  - `-ctkd q8_0 -ctvd q8_0` lowers context ceilings.
  - Near the VRAM limit the server may load and then crash on the first request with a cuBLAS handle error.
  - `-bs` (GPU sampling) is experimental.
  - The CUDA fusions don't apply to Vulkan or ROCm.
  - Acceptance on code deep in the window is 59–83%, and lower for sampled agent work.
  — [sudoingX](https://github.com/sudoingX/qwen4-35b-mtp)
- Issues linked from PR #33626:
  - Vulkan prefill is 10–16% slower on Qwen4-35B-A3B (RX 7900 XTX, Windows).
  - IQ2_S fails on HIP.
  - Docker Model Runner on macOS fails with "unknown pre-tokenizer type qwen4".
  - llama-cpp-python >=0.3.24 can't serve Qwen4.
  — [PR #33626](https://github.com/ggml-org/llama.cpp/pull/33626)
- Ollama's default draft depth of 4 causes CPU spill on 24 GB cards at 32K context and makes decode about 7x slower. — [computingforgeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- The ggml-org "-old" Q6_K has no MTP sidecar, so draft-mtp errors. — [computingforgeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- Generic llama.cpp draft-mtp bugs, seen on Qwen3.6 and Gemma 4 and not confirmed on Qwen4:
  - #23264: crash in long chats while creating a context checkpoint.
  - #23395: crash on reload after sleep.
  - #23302: `--spec-draft-n-max 3` output diverges from the non-speculative baseline, while 2 matches.
  - #24795: Gemma 4 draft load crash on b9702 and b9717.
  — [#23264](https://github.com/ggml-org/llama.cpp/issues/23264), [#23302](https://github.com/ggml-org/llama.cpp/issues/23302), [#23395](https://github.com/ggml-org/llama.cpp/issues/23395), [#24795](https://github.com/ggml-org/llama.cpp/issues/24795)
- Some community users saw no gain from MTP, or a slowdown. — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)

### Inferences
- Anyone who downloaded GGUF or safetensors before 2026-12-07 still has the old MTP head. Re-graft or re-download before benchmarking n-max of 2 or more.
- Gemma's 50+ TPS target on b12651 is unaffected, because Qwen4 MTP needs only the newer runtime (b12969 or later).

### Gaps
- No Qwen4-specific draft-mtp bug report on ggml-org/llama.cpp was found in search. It may exist but not be indexed yet.
