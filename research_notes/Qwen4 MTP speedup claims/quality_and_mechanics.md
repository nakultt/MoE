# Qwen4-35B-A3B MTP speculative decoding: quality impact and technical mechanics

Research date: 2026-12-09. Qwen4-35B-A3B was released on 2026-12-03/04, so Qwen4-specific evidence is about a week old and thin. Where Qwen4 data is missing, the notes use Qwen3.6-35B-A3B and 27B (the same MTP family in llama.cpp) and general theory, and label it as such.

Model facts used below. Qwen4-35B-A3B has 35B total and 3B active parameters, a 20B n-gram embedding and a 2B MTP module. The MTP module is "1 layer, trained with multi-steps". It has 40 layers (30 Gated DeltaNet and 10 Qwen Sparse Attention) and 256 experts, with 8 routed plus 1 shared active per token — [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B); [Raschka architecture gallery, 2026-12-03](https://sebastianraschka.com/llm-architecture-gallery/models/qwen4-35b-a3b/). The model card's 2026-12-07 note says: "The Multi-Token Prediction (MTP) module has been updated to improve generation speed; the main model weights remain unchanged, so output quality should be unaffected." — [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B)

## 1. Is MTP speculative decoding lossless? Reported output changes, tool calling, thinking, structured output, temperature

### Takeaway
In theory, yes. The base model verifies every drafted token, so greedy output should match and sampled output should keep the same distribution. In practice, llama.cpp is *numerically* not bit-identical. Different batch sizes use different kernels, so greedy output can diverge after some tokens, mostly at low-bit quants and larger draft lengths. The divergence is small: one user reported 100% to 97% on a strict-JSON benchmark. No Qwen4-specific report of broken tool calling or thinking mode was found.

### Cited Findings
- Speculative sampling with rejection-sampling verification is provably output-distribution-preserving for the target model — [Leviathan et al., 2023, arXiv:2211.17192](https://arxiv.org/abs/2211.17192)
- DeepSeek-V3 trained MTP modules mainly to improve the model, then reused them for speculative decoding at inference. The paper reports a second-token acceptance of about 85-90% and about 1.8x TPS. The MTP modules can be discarded and the main model works on its own — [DeepSeek-V3 Technical Report, arXiv:2412.19437](https://arxiv.org/abs/2412.19437)
- Unsloth says MTP "enables faster inference without accuracy loss" because "only verified tokens are kept" (accessed 2026-12-09) — [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp.md)
- The Qwen card says the updated MTP module (2026-12-07) leaves the main weights unchanged, "so output quality should be unaffected" — [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B)
- A MindStudio hands-on (2026-12-07) states that Qwen4 MTP output is identical to standard decoding. It is one test, not a systematic check — [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf)
- **Reported divergence (Qwen3.6-27B, llama.cpp, May 2026):** Issue #23302 reported changed greedy output at `--spec-draft-n-max 3` but not at 2. It was closed because no fixed seed was set — [llama.cpp #23302](https://github.com/ggml-org/llama.cpp/issues/23302)
- The follow-up issue #23335 used a fixed seed. At Q4_K_M, output differed from the no-speculation baseline at all draft widths on build 9216. On b9222 it matched up to width 2 and diverged at 3-4. Q8_0 matched at all widths. A Q6_K_XL user on an RTX 5090 reported a strict-JSON extraction benchmark falling from 100% to 97% with MTP. ggerganov said this is expected because "different kernels are used for different batch sizes". am17an said F32 flash attention may approximate batch invariance, but the result would only be close, not identical. The issue was closed with no fix — [llama.cpp #23335](https://github.com/ggml-org/llama.cpp/issues/23335)
- In the original llama.cpp MTP PR, the author ran AIME2026 four times with MTP on Qwen3.6. Scores were "within expectation" and matched Qwen's reported value. The PR makes no formal losslessness claim — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)
- Some garbage output blamed on speculative decoding turned out to be a broken CUDA path in the base model, with speculation fully disabled (Qwen3.8-27B, WSL). Test without `--spec-type` before blaming MTP — [llama.cpp discussion #27164](https://github.com/ggml-org/llama.cpp/discussions/27164)
- Tool-call failures in Qwen llama.cpp reports came from chat-template and thinking detection, not MTP. Tool calls were captured into `reasoning_content` — [llama.cpp #20809](https://github.com/ggml-org/llama.cpp/issues/20809); [llama.cpp #20837](https://github.com/ggml-org/llama.cpp/issues/20837)
- Backend bug: the Vulkan path produced garbled output with near-zero acceptance in the MTP PR, because a dependency (#22400) was not implemented for Vulkan — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)
- vLLM Qwen4 recipe: MTP (`num_speculative_tokens: 3`) runs alongside `--tool-call-parser qwen4 --reasoning-parser qwen4`. No interaction caveat is listed. Thinking is disabled with `reasoning_effort: none` — [vLLM recipe](https://recipes.vllm.ai/Qwen/Qwen4-35B-A3B)
- Temperature: acceptance falls at higher temperature. One troubleshooting article puts the threshold at "above ~0.7", below which drafts stop paying off when acceptance is under about 60% (May 2026, Qwen3 generic) — [DEV Community, A. West](https://dev.to/alanwest/why-mtp-doesnt-speed-up-your-llamacpp-inference-and-how-to-actually-fix-it-2m2m). Qwen4's recommended thinking-mode sampling is temp 1.0 / top_p 0.95 / top_k 20. Non-thinking is temp 0.7 / top_p 0.8 / top_k 20 / presence_penalty 1.5 — [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B)
- Unsloth's Qwen4 MTP speed benchmarks were run with "greedy, thinking off". No thinking-mode or sampled speedups are published — [Unsloth Qwen4 docs](https://unsloth.ai/docs/models/qwen4)

### Inferences
- "Lossless" holds mathematically. Real engines give "numerically near-identical" output: greedy is reproducible only with a fixed seed and batch-invariant kernels. Expect occasional token divergence, especially at Q4 and below with draft length 3 or more. Benchmark-level quality differences should be within noise. The 100% to 97% strict-JSON drop is one data point (Qwen3.6, not Qwen4).
- Most "MTP broke tool calls" symptoms are probably parser, template or backend bugs. Separate them by diffing output with and without `--spec-type draft-mtp`.
- Recommended Qwen4 sampling (temp 1.0 when thinking, 0.7 when not) is well above greedy. Real-world acceptance and speedup are therefore likely lower than Unsloth's greedy benchmarks.

### Gaps
- No Qwen4-specific losslessness audit (greedy diff test) was found in llama.cpp, vLLM or SGLang.
- No Qwen4 reports were found of MTP breaking tool calling, thinking or JSON/grammar-constrained output. Absence may reflect a release only about 6 days old.
- No report says whether llama.cpp grammar-constrained (JSON schema) sampling is applied to MTP drafts or only at verification.

## 2. Acceptance rates by task type and how they drive speedup

### Takeaway
The only Qwen4 acceptance figures are aggregate greedy numbers from Unsloth: about 0.89 at depth 1, 0.68 at depth 2 and 0.48-0.51 at depth 3. They give about 1.3x (1.28-1.40x). Qwen3.6 per-task data shows code and repetitive or structured output accept best (about 90%). Translation and explanatory prose accept worst (about 54-66%). The Qwen4 single-anecdote data agrees: repetitive JSON reached 1.35x while a coding prompt gained only 4%.

### Cited Findings
- **Qwen4 (Unsloth, page updated 2026-12-08, UD-Q4_K_XL, greedy, thinking off):** acceptance was about 0.89 at n-max 1, 0.68 at 2 and 0.48-0.51 at 3. RTX 5090 code reached 224.0 tok/s at depth 1 (1.28x). Mac M5 Max code reached 1.33x at depth 1 and 1.40x at depth 2. A100 ran 216-219 tok/s at depth 2 versus 195-196 at depth 1. "Depth 3 and 4 were slower than depth 2." Headline: "MTP to allow 1.3x faster decoding". The Dec 8 update says the "New official Qwen MTP" gives "15-20% faster inference" — [Unsloth Qwen4 docs](https://unsloth.ai/docs/models/qwen4); [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp.md)
- **Qwen4 (MindStudio, 2026-12-07, 3-bit GGUF, unnamed 48 GB GPU, llama.cpp, no flags stated):** a coding prompt went from about 112 to about 116 tok/s (about 4%). A 3,000-token repetitive JSON run went from about 110 to about 149 tok/s (about 1.35x), with about 59% of drafted tokens accepted and 2.76 tokens per step at a 3-token draft. The article says general chat and coding see "a smaller, single-digit-percentage gain" — [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf). The article also cites a model-card claim of 1.1-1.3x on H200, but that claim is **not present** on the current HF card — [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B)
- **Qwen3.6-27B (dense) per-task, llama.cpp PR (May 2026, DGX Spark, Q8, 3 drafts):** aggregate acceptance was about 72%, with about 2.4x less wall time. Acceptance ranged from about 54% (translation) and about 66% (explanation prompts) to about 91% (code_python). Lowering draft max to 2 raised acceptance — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)
- **Qwen3.6-35B-A3B (MoE) in the same PR:** a 6 GB 3060 laptop went from about 23 to about 29 tok/s at N=2 (about 1.26x), and larger N lowered acceptance and speed. Strix Halo at Q8 went from about 40 to about 70 tok/s — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)
- Agentic tool-call turns on Qwen3.6-27B averaged 88% draft acceptance (blog) — [jeanfbrito, 1.5x faster agentic coding](https://jeanfbrito.github.io/posts/mtp-qwen3.6-27b-llama-cpp/). Under MLX, a separate write-up reports the draft supplied 79% of tool-call structure tokens and 78% of argument tokens — [Towards Data Science](https://towardsdatascience.com/speculative-decoding-makes-tool-calls-faster-agents-need-a-cache)
- MTP slows prefill in llama.cpp, because of device-to-host embedding transfers. One test dropped from about 1315 to 665 tok/s. This hurts prompt-heavy agent workloads with short outputs — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)
- vLLM/AMD on Qwen3-Next with k=1: mean acceptance length 1.91, per-position acceptance 0.906 — [ROCm/ATOM PR #772](https://github.com/ROCm/ATOM/pull/772). Acceptance falls for the 2nd and 3rd speculative tokens when a head trained for next-token prediction is reused recursively — [Red Hat, 2026-09-08](https://developers.redhat.com/articles/2026/09/08/optimize-vllm-speculative-decoding-fastmtp-heads). Qwen4's head is "trained with multi-steps", which is meant to mitigate this — [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B)
- Long context: one blog argues acceptance "plummets" as context grows. This is opinion, not measured — [gopenai blog](https://blog.gopenai.com/the-mtp-with-llama-cpp-looks-great-but-there-are-deadly-drawbacks-889547d42eb4)
- Speedup arithmetic: expected tokens per verification step = (1 - a^(k+1)) / (1 - a) for per-token acceptance a and draft length k. Speedup = that number divided by (step-cost ratio of the verify pass plus draft cost) — [Leviathan et al., arXiv:2211.17192](https://arxiv.org/abs/2211.17192)

### Inferences
- Rough ordering for Qwen4, extrapolated from Qwen3.6 and the single Qwen4 anecdote: repetitive JSON or boilerplate, then code, then tool-call arguments, then English explanation, then translation and non-English prose. Qwen4's aggregate 0.68 at depth 2 is already lower than Qwen3.6-27B's per-task code numbers, so the Qwen4 head may be weaker or the greedy mix may differ.
- Speedup follows tokens per step minus overhead. At about 0.68 acceptance and depth 2, roughly 1.4-1.7 extra tokens per step are expected before verify costs. On a 3B-active MoE, verify costs eat much of that, so the result is about 1.3x.

### Gaps
- No Qwen4 per-task acceptance (math, non-English, long context) has been published. The only per-task data is Qwen3.6.
- No measured Qwen4 acceptance-versus-context-length data was found.
- The source of MindStudio's "1.1-1.3x on H200" claim could not be found on the current model card. It may have been removed with the 12-07 MTP update.

## 3. Why small-active-param MoE (A3B) gets smaller speculative gains than dense models

### Takeaway
Plain decoding of an A3B model already reads only about 3B parameters' worth of weights per token, so it is fast and the bandwidth-saving lever is small. Verifying k+1 tokens in one pass activates the *union* of each token's experts. On an MoE, verification bytes therefore grow with k, while on a dense model they stay nearly flat. Gains are smaller and the optimal draft length is shorter (1-2). With CPU-offloaded experts, verification runs on slow CPU expert compute and MTP can be a net loss.

### Cited Findings
- On a dense model, verifying k tokens reuses the same weights, so the pass costs about one decode step when memory-bound. On an MoE, "different branches activate different experts, expanding the union of activated experts and substantially increasing target-side verification cost" — [EVICT, arXiv:2605.00342](https://arxiv.org/abs/2605.00342)
- "Verification can thus become more expensive than autoregressive decoding, negating both the benefits of sparse activation and speculation" — [MoE-Spec, arXiv:2602.16052](https://arxiv.org/html/2602.16052v1)
- MoE verification cost depends on the number of distinct experts selected and is not linear in k. Per-slot kernels re-read experts per token; deduplicating kernels read each once but have lower effective bandwidth (ratio r = 0.32-0.75). The optimal draft length is a monotone staircase function of acceptance. Tested on llama.cpp CUDA/Metal and MLX-LM (DeepSeek-V2-Lite) — [Lan, arXiv:2610.34440, Oct 2026](https://arxiv.org/abs/2610.34440)
- Counterpoint: at moderate batch sizes, speculative decoding is effective over a *wider* batch range for sparse MoEs than for dense models. This is a serving and batching result, not a single-user result — [MoESD, arXiv:2505.19645](https://arxiv.org/html/2505.19645v4)
- Static K can cause up to 1.5x slowdown on MoE. Utility-based adaptive K holds slowdown to 5% and gains 7-14% — [Cascade, arXiv:2506.20675](https://arxiv.org/abs/2506.20675)
- Unsloth: dense models "benefit most". Gemma-4-31B dense reaches >1.4x and Gemma QAT 1.5-2.2x, versus Qwen4 A3B at about 1.3x — [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp.md); [Unsloth Qwen4 docs](https://unsloth.ai/docs/models/qwen4). Dense Qwen3.6-27B got about 2.4x and 23 to 42 tok/s in the llama.cpp PR, versus about 1.26x for 35B-A3B on a small GPU — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)
- **Local measurement in this repo (README, Dec 2026, RTX 4060 Laptop 8 GB, Qwen4 UD-Q4_K_XL, runtime b12973):** `-ncmoe 37` plus built-in MTP at draft 1 / 2 / 3 gave 33.8 / 30.2 / 26.1 TPS, with acceptance about 0.40. Without MTP, `-ncmoe 36` gave 34.62 TPS. The note says "every drafted token is verified through CPU-resident experts, so it stays off". In the earlier Qwen3.6 test, 27.40 TPS with MTP off fell to 9.5-10.7 TPS with MTP on. See `E:/Github/MoE/README.md`, sections "Qwen embedded-MTP comparison" and "Qwen4 35B A3B and the second llama.cpp runtime".

### Inferences
- A3B makes speculation worse in three ways. First, the baseline per-token weight read is already small, so the fixed overheads (draft layer, sampling, graph re-capture) are relatively large. Second, each extra verified token adds roughly up to 8 new routed experts of weight reads. Third, Qwen4 is a hybrid with 30 Gated DeltaNet layers: recurrent-state rollback or checkpointing on rejection adds bookkeeping that attention-only dense models avoid (this point is inferred, not sourced).
- With partial CPU offload, the extra experts that verification touches run on CPU, which is compute- and bandwidth-limited at about 50-100 GB/s. The verify pass then costs much more than one decode step, and MTP turns negative, as this repo measured.

### Gaps
- No Qwen4-specific paper or benchmark compared MoE and dense speculative cost directly. The arXiv results use other MoEs (DeepSeek-V2-Lite and others).
- Whether llama.cpp's Qwen4 path deduplicates experts in verification is undocumented.

## 4. Interaction with quantization (MTP head and body), KV cache quant, context length, batch size, CPU offload

### Takeaway
Head quantization matters. Unsloth deliberately keeps the Qwen4 MTP head 1-2 bit-levels above the body (Q4_K for ≤Q3 quants, Q5_K for Q4 quants, up to BF16 for Q8). Low-bit body quants also raise greedy divergence. KV quant has no Qwen4-specific MTP evidence. Batch above 1 is weakly supported in llama.cpp MTP. CPU offload of experts is the main reason to leave MTP off.

### Cited Findings
- Unsloth Qwen4 head precision: UD-IQ1_S to UD-Q3_K_XL use Q4_K (0.49 GB). UD-IQ4/UD-Q4 use Q5_K (0.59 GB). UD-Q5 uses Q6_K (0.71 GB). UD-Q6_K/Q6_K_XL use Q8_0 (0.92 GB). UD-Q8_K_XL uses BF16 (1.72 GB). The head is "embedded" in all quants, with "no separate MTP file and no `-md` flag". The MLX quant has no MTP head — [Unsloth Qwen4 docs](https://unsloth.ai/docs/models/qwen4)
- "Some MTP heads are sensitive to aggressive quantization". An acceptance drop after re-quantizing is "usually why"; "the MTP head suffered more than the main weights" (May 2026, generic Qwen3) — [DEV Community, A. West](https://dev.to/alanwest/why-mtp-doesnt-speed-up-your-llamacpp-inference-and-how-to-actually-fix-it-2m2m)
- Gemma comparison in this repo: a Q8 MTP drafter gave 51.51 TPS versus 48.95 for a Q4 drafter at draft length 2, same body. See `E:/Github/MoE/README.md` "Gemma MTP and CPU-offload comparison".
- Body quant and divergence: Q4_K_M diverged from greedy baseline at widths 3-4, while Q8_0 matched at all widths (Qwen3.6-27B) — [llama.cpp #23335](https://github.com/ggml-org/llama.cpp/issues/23335)
- Runtime regression: in this repo, llama.cpp b12973 (needed for Qwen4) cut Gemma 4's MTP acceptance from 0.997 to 0.659 (55.5 to 44.4 TPS). MTP acceptance is therefore build-sensitive. See `E:/Github/MoE/README.md` "Qwen4 35B A3B and the second llama.cpp runtime".
- KV cache: the PR includes a q4_0-KV 5090 test of 64 to 105 tok/s on a long chat. KV quant is not documented as an MTP issue — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673). Generic advice: multiple candidates churn the KV cache, so keep VRAM below about 95% and shorten context or draft window if needed — [DEV Community](https://dev.to/alanwest/why-mtp-doesnt-speed-up-your-llamacpp-inference-and-how-to-actually-fix-it-2m2m)
- Qwen4 KV is small: only 10 QSA layers keep KV (2 KV heads). 32K context costs about 340 MiB at Q8 — `E:/Github/MoE/README.md`. vLLM supports `--kv-cache-dtype nvfp4` for Qwen4 — [vLLM recipe](https://recipes.vllm.ai/Qwen/Qwen4-35B-A3B)
- Batch and parallel: llama.cpp MTP parallel decoding is "supported but not fully optimized", and one user saw `n_parallel` above 1 rejected at load — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673). The vLLM MI350X note says `--monokernel` covers decode of up to 16 rows, which is "4 requests with MTP". Each request uses 4 rows (1 + 3 drafts), so speculation consumes batch capacity — [vLLM recipe](https://recipes.vllm.ai/Qwen/Qwen4-35B-A3B)
- CPU offload: Unsloth says "try depth 1 when experts spill to CPU" and notes gains are smaller on lower-bandwidth devices — [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp.md)
- CUDA graph re-capture from variable accepted counts can add per-step overhead. Diagnose with `GGML_CUDA_DISABLE_GRAPHS=1` — [DEV Community](https://dev.to/alanwest/why-mtp-doesnt-speed-up-your-llamacpp-inference-and-how-to-actually-fix-it-2m2m)
- Backends: Vulkan MTP was broken at PR time, and ROCm `-sm tensor` on 3 GPUs hit an assertion — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)

### Inferences
- Use a Unsloth quant whose embedded head is at least Q5_K (UD-Q4 tier or above). Prefer Q6/Q8-tier body quants when greedy reproducibility matters.
- Under high-concurrency serving, MTP's extra rows compete with real requests. Gains shrink as batch grows, until the system is compute-bound (MoESD argues MoE keeps gains over a wider range than dense).
- Context length: Qwen4's tiny KV means attention cost grows slowly with context. Any acceptance decline at long context is a model effect, not memory pressure. This is unmeasured.

### Gaps
- No Qwen4 measurement of acceptance versus head precision (for example Q4_K versus BF16 head on the same body).
- No Qwen4 data on KV-quant effects on acceptance, or on acceptance versus context length.
- No vLLM/SGLang Qwen4 batch-sweep data for MTP.

## 5. Extra VRAM cost of MTP layers

### Takeaway
For Qwen4 GGUF the head itself costs 0.49-1.72 GB depending on quant (about 0.6 GB at Q4-tier). Add the drafter's own context and KV plus compute buffers. Unsloth advises budgeting about 2 GB headroom. llama.cpp's PR measured about 2.5 GiB total in one Qwen3.6 setup, "<10%" of usage. In BF16 safetensors the MTP is 2B params (about 4 GB).

### Cited Findings
- Qwen4 head sizes are 0.49 / 0.59 / 0.71 / 0.92 / 1.72 GB across Unsloth quant tiers. Unsloth says the head "accounts for 0.49 to 1.72 GB" — [Unsloth Qwen4 docs](https://unsloth.ai/docs/models/qwen4); [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp.md)
- Unsloth advises "~2 GB additional RAM/VRAM headroom" for MTP — [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp.md)
- llama.cpp loads the MTP head as a separate model with its own context and KV cache. In one setup VRAM cost was about 2.5 GiB, which the author called "<10%" of usage — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)
- Qwen4 MTP is 2B parameters — [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B). FP8 GPU-resident weights total 39.7 GB versus 72.7 GB BF16 in vLLM. The recipe gives no MTP-only figure — [vLLM recipe](https://recipes.vllm.ai/Qwen/Qwen4-35B-A3B)
- Local data (8 GB 4060): MTP at `-ncmoe 37` used about 6.5 GiB, versus 6,491 MiB without MTP at `-ncmoe 36`. The MTP run moved one more layer of experts to CPU to fit — `E:/Github/MoE/README.md`

### Inferences
- On VRAM-limited GPUs, MTP's about 0.6-2 GB forces more experts onto the CPU. That costs plain-decode speed on top of the verification penalty, a double hit for 8-16 GB cards.

### Gaps
- No precise vLLM/SGLang VRAM delta for enabling Qwen4 MTP was found.

## 6. Recommended flags/settings and when to leave MTP off

### Takeaway
llama.cpp: `--spec-type draft-mtp --spec-draft-n-max 2` with a recent Unsloth Qwen4 GGUF (head is embedded). Try 1 if any experts are on CPU. vLLM: `--speculative-config '{"method":"mtp","num_speculative_tokens":3}'`, plus `"index_share_for_mtp_iteration":true` on supported GPUs. Leave MTP off when experts are CPU-offloaded, VRAM is tight, the workload is prompt-heavy with short outputs, the backend is Vulkan, or acceptance is below about 60-70%. Always A/B on your own hardware.

### Cited Findings
- **llama.cpp / Unsloth (2026-12-08):** "Draft depth 2 is the recommended default" (`--spec-draft-n-max 2`), and Unsloth sets it automatically. "Depth 3 and 4 were slower than depth 2." Thinking-mode sampling in the example: `--temp 1.0 --top-p 0.95 --top-k 20 --min-p 0.0` — [Unsloth Qwen4 docs](https://unsloth.ai/docs/models/qwen4). The general docs say "do not assume 2 is optimal": try 1-6. For Qwen4, start at 2 and try 1 when experts spill to CPU. Use `-ot per_layer_token_embd=CPU` for the n-gram table. Compare decode speed "with and without MTP on your hardware" — [Unsloth MTP docs](https://unsloth.ai/docs/models/mtp.md)
- The Dec 8 Unsloth update ships the "New official Qwen MTP", which matches the Qwen card's 12-07 MTP update. GGUFs downloaded before 12-08 likely carry the older head, so re-download for the faster head — [Unsloth Qwen4 docs](https://unsloth.ai/docs/models/qwen4); [Qwen model card](https://huggingface.co/Qwen/Qwen4-35B-A3B)
- `--spec-draft-p-min` was a post-merge TODO for MTP in May 2026 — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673). Unsloth later attributed a Qwen3.6 jump from 1.4x to 1.8x to `--spec-draft-p-min 0.75` (search-result summary, not verified on a primary page) — via search summary of [levelup/gitconnected](https://levelup.gitconnected.com/llama-cpps-multi-token-prediction-made-every-benchmark-you-ve-read-obsolete-3d5f7ff11956). Unsloth's Qwen4 page does not mention p-min — [Unsloth Qwen4 docs](https://unsloth.ai/docs/models/qwen4)
- **vLLM (needs ≥0.36.0 nightly or `vllm/vllm-openai:qwen4`):** `--speculative-config '{"method":"mtp","num_speculative_tokens":3,"index_share_for_mtp_iteration":true}'` on B300 FP8. Ascend uses it without index-share. Parsers: `--tool-call-parser qwen4 --reasoning-parser qwen4` — [vLLM recipe](https://recipes.vllm.ai/Qwen/Qwen4-35B-A3B)
- vLLM Qwen3.x history: `num_speculative_tokens: 2` errored for some users with `qwen3_next_mtp` — [vLLM forum](https://discuss.vllm.ai/t/qwen3-5-27b-fp8-speculative-decoding/2447.md); [HF discussion](https://huggingface.co/nvidia/Qwen3.5-397B-A17B-NVFP4/discussions/10)
- Turn-off signals: acceptance below about 60% means no gain, and above about 70% MTP is "earning its keep". Read `n_accept` in `-v` logs — [DEV Community](https://dev.to/alanwest/why-mtp-doesnt-speed-up-your-llamacpp-inference-and-how-to-actually-fix-it-2m2m). Prefill slowdown hurts long-prompt workloads, and Vulkan is broken — [llama.cpp PR #22673](https://github.com/ggml-org/llama.cpp/pull/22673)
- Local verdict for 8 GB RTX 4060 plus CPU experts: MTP off is fastest for Qwen4 and Qwen3.6, while Gemma 4 (fewer CPU layers, separate Q8 drafter, draft 2) gains about 1.65x — `E:/Github/MoE/README.md`

### Inferences
- Decision rule:
  - Full-GPU Qwen4 (24 GB+ or multi-GPU, no expert offload): enable MTP at depth 2. Expect about 1.15-1.4x on code and structured output, and near 1.0-1.1x on chat or prose at recommended sampling temps.
  - Partial expert offload: test depth 1. If it is not faster, leave MTP off.
  - Heavy offload (8 GB cards): off.
- When strict reproducibility or bit-exact eval parity matters, disable MTP or use Q8 with depth ≤2 and a fixed seed.

### Gaps
- No authoritative Qwen-team (official) llama.cpp or SGLang MTP flags for Qwen4 were found. The HF card's serving commands contain no MTP flags.
- No Qwen4 measurement of `--spec-draft-p-min` was found.
