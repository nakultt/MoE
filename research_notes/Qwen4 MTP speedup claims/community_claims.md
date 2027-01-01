# Community claims and sentiment: Qwen4-35B-A3B MTP speedups (as of 2026-12-09)

Access notes: X/Twitter returned HTTP 402 to the fetch tool, so post text there could not be read; X claims below come only from search-result snippets. Reddit (reddit.com) refused fetching; the r/LocalLLaMA thread is known only through a secondhand summary (pasqualepillitteri.it). No Hacker News thread on Qwen4 MTP was found. No YouTube videos were found or checked. Most evidence is Hugging Face discussions, blogs and tech sites.

Timeline context: Qwen4-35B-A3B had day-0 vLLM support on 2026-12-04. Qwen pushed "Update MTP weights (1207)" to the official repo on 2026-12-07, and the viral wave of speedup claims followed on Dec 7-9.

## What are the most-shared claims, with exact numbers and conditions?

### Takeaway
The most-shared numbers come from Unsloth's B200 table (1.31x to 1.51x built-in, 1.34x to 1.63x with a separate Q8_0 MTP file, vs. 146.6 tok/s no-MTP) and the "+15-20% faster" framing of the Dec 7 head update. Social posts amplified "+25% coding speed" and a 32 to 52 tok/s M4 result. No source found supports a flat, general "2x".

### Cited Findings
- Qwen's official repo got two commits titled "Update MTP weights (1207)". The Dec 7 commit replaced the last 3 of 33 files (about 9.75 GB). The Dec 8 commit only edited the model card. Qwen published no tok/s numbers and says main weights and answer quality are unchanged — [pasqualepillitteri.it, 2026-12-08](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Unsloth (danielhanchen, pinned HF discussion #66, about 2026-12-07, titled "Official Qwen4 MTP Update +15-20% faster"). Acceptance for drafts 1/2/3 went from 0.87/0.49/0.16 to 0.85/0.68/0.54. Mean accepted length went from 2.51 to 3.07. Built-in MTP: 192.1 to 220.8 tok/s (1.31x to 1.51x). Separate Q8_0 MTP file: 196.0 to 237.9 tok/s (1.34x to 1.63x). Hardware and workload are not stated in the post — [HF unsloth discussion #66](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/66)
- Secondary coverage adds the setup for that table: B200, llama.cpp, UD-Q4_K_XL, 13 requests, 3 draft tokens, no-MTP baseline 146.6 tok/s — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- X account FHILY (@Oluwaphilemon1) headline: updated MTP head "Boosting Coding Speed by 25%", tested with tqLLM. A search snippet ties this to RTX 5060 Ti coding at 129 to 161 tok/s, with prose only about 4-8% better. Post text was not readable (X blocked) — [X post](https://x.com/Oluwaphilemon1/status/2130460919327301992)
- X account Qwen AI Fans (@QwenAIFans): the official MTP module was updated and users need not re-download the whole model. No numbers were visible; the fetch returned 402 — [X post](https://x.com/QwenAIFans/status/2129961186972352882)
- Hack-Log (note.com, 2026-12-08), 16GB M4 Mac, UD-IQ1_S, llama.cpp fb8774a, temp 0. Code and calculation prompts: about 32 tok/s without MTP, 38-39 with the old MTP, about 52 with the grafted new MTP at 3 drafts. Notes and translation prompts saw little or no gain — [note.com Hack-Log](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- Strata engine, 6 requests with identical answers, old head vs. new head: +6% to 13%. Examples: 385 to 414 tok/s on RTX PRO 6000, 389 to 418 on RTX 5090 laptop, 98 to 111 on RX 7900 XT. ASUS GX10 (HF discussion #114): +6.3% (49.3 to 52.4 tok/s), first-token latency 309 to 178 ms — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- r/LocalLLaMA thread [1yf212f](https://www.reddit.com/r/LocalLLaMA/comments/1yf212f/) as summarized secondhand (usernames not given): 1-24 parallel requests, acceptance about 55% to 75%, latency down 21-32%; 5070 Ti + 4070 Ti at 1 to 3 draft tokens, peak 200 to 265 tok/s; 8 GB RTX 3070 Ti, 60-70 to 90-100 tok/s; 12 GB RTX 4070, 94.5 to 102 tok/s — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- MindStudio (2026-12-07), 3-bit GGUF on an unnamed 48GB GPU, llama.cpp. Standard coding prompt: about 112 to 116 tok/s (about 4%). Repetitive JSON of about 3,000 tokens: about 110 to 149 tok/s (about 1.35x), 59% acceptance, about 2.76 tokens per step. The article says the model card cites 1.1x-1.3x on H200 — [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf)
- vLLM day-0 blog (2026-12-04), one B300, FP8, MTP-3, SPEED-Bench prompts: 514 tok/s per request at concurrency 1, 336 at concurrency 4, 2.25 accepted tokens per step of 3. It gives no no-MTP baseline, so no speedup multiplier — [vLLM blog](https://vllm.ai/blog/2026-12-04-qwen4-35b-a3b)
- Community fine-tuned head DevDock-AI "Speedy-MTP": stock MTP 172.4 vs. 189.2 tok/s with the fine-tuned head plus draft vocab (+9.7%) on replayed coding-agent turns, and about 4-10% in general (search-snippet level, page not fetched) — [HF DevDock-AI](https://huggingface.co/DevDock-AI/Qwen4-35B-A3B-Speedy-MTP)

### Inferences
- "+15-20%" (the Unsloth title) measures new head vs. old head. The 1.5-1.6x figures measure MTP vs. no MTP. Retellings often blend the two, which inflates perceived gains.
- The largest numbers (1.51-1.63x, 1.35x, 32 to 52) all come from datacenter GPUs, code or calculation prompts, repetitive JSON, or temp-0 runs.

### Gaps
- No primary X posts by Qwen team members, ggerganov or llama.cpp contributors could be read (X blocked). No original viral "2x" post was located.
- The Reddit thread could not be read directly; usernames and replies are unverified.
- No YouTube or Hacker News coverage was found.

## Which claims were cherry-picked vs. representative?

### Takeaway
Headline gains cluster on code, math, repetitive JSON, temp-0, short-context, single-stream runs with the model fully on a large GPU. Mixed and prose workloads typically see 4-13%.

### Cited Findings
- MindStudio's 1.35x is on repetitive JSON; the same rig's normal coding prompt gained about 4%. Single machine, few prompts, 3 timed runs — [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf)
- Hack-Log's 32 to 52 tok/s is code and calculation only, at temp 0; notes and translation saw little gain, and Japanese text had 35-52% acceptance with no benefit and sometimes slowdown — [note.com Hack-Log](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- The FHILY "+25%" is coding; the snippet reports prose at about 4-8% — [X post](https://x.com/Oluwaphilemon1/status/2130460919327301992)
- Unsloth's table is a B200 with 13 requests; the post itself omits hardware and workload — [HF discussion #66](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/66)
- Strata's more conservative 6-13% used 6 requests with identical answers on varied consumer and pro GPUs — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Users report about 90% acceptance with `--spec-draft-n-max 3` specifically when coding (beginor, piloponth) — [HF discussion #66](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/66)
- ComputingForGeeks, llama.cpp b12973, Q4_K_M, 1x RTX 4090, 32K context: off 157.9 tok/s; 1 draft 177.7 (+13%, acceptance 0.77); 2 drafts 169.5 (+7%); 3 drafts 166.9 (+6%, acceptance 0.43). This is a more general-workload picture — [ComputingForGeeks, updated 2026-12-08](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- Note: those ComputingForGeeks acceptance numbers predate or ignore the Dec 7 head (the model card was read 2026-12-04), so they may understate the new head.

### Inferences
- Representative single-user consumer-GPU gains from the updated head look like 5-25%. 1.3-1.6x is plausible on datacenter GPUs and code-heavy output.
- Acceptance-rate claims of about 90% are workload-specific (code); prose and non-English text sit much lower.

### Gaps
- No controlled multi-workload, multi-hardware benchmark exists from Qwen or llama.cpp maintainers.

## What did skeptics and maintainers say?

### Takeaway
Maintainer replies were operational (fixing the graft script), not defenses of the numbers. Skepticism comes from users reporting no gain and from writers stressing that Qwen published no speed numbers.

### Cited Findings
- danielhanchen (Unsloth) replied only to fix the `graft_mtp.py` compatibility bug ("graft script got fixed"); shkshk had posted a patch for newer `huggingface_hub` (httpx) — [HF discussion #66](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/66)
- KilluaHatake suspected Strata was still serving the old MTP, which would make some reported gains invalid — [HF discussion #66](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/66)
- Pillitteri notes Qwen published no speed numbers, all figures are from distributors or users, Reddit results "varied widely", some users lost speed with some files, and readers should measure on their own workload — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- ISTA-DASLab's own H200 test showed 0.9-1.5x, so a small loss is possible (as reported secondhand) — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Quality and compatibility side issues: adrianvlupu saw `<think...>` and `<function=...>` tags leak with UD-Q6_K_XL on recent llama.cpp. mandrk saw much slower prompt processing and TTFT with `--mmproj` — [HF discussion #66](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/66)

### Inferences
- No maintainer publicly endorsed a "2x" figure. Unsloth's own title claims +15-20% for the head update.

### Gaps
- No statements from ggerganov, llama.cpp contributors or named Qwen team members could be retrieved (X inaccessible; none surfaced in search).

## Reports of no gain or slowdowns, and why

### Takeaway
Slowdowns are well documented and tied to memory pressure (offload to CPU or RAM, tight VRAM, the extra MTP file), deep draft depth, long context, multi-stream serving, Apple-silicon Ollama defaults, and non-English or prose text.

### Cited Findings
- Offload: Ollama with default draft 4 at 32K on a 24 GB RTX 4090 overflowed (39% CPU / 61% GPU) and dropped to 20.8-21.5 tok/s, vs. 137.9-146.4 with MTP off. Draft 2 at 8K fully on GPU reached 169.5-176.9 (about +20%) — [ComputingForGeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- Batch and concurrency: vLLM FP8 on 2x 4090 with MTP-3 gave about +9% single-stream (165.7-166.1 vs. 150.4-152.6). At 4 streams, MTP was worse: 255.0 vs. 392.6 aggregate, because the KV cache shrank from 83,700 to 14,385 tokens. The author recommends MTP off for multi-user serving — [ComputingForGeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- Long context: 256K with q8_0 KV and 1 draft gave 48.4-49.3 tok/s — [ComputingForGeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- 8GB VRAM (RTX 3070 Ti, 8GB Lab, about 2026-12-05): official Strata plain 51.22 tok/s vs. MTP spec 2 at 46.47, slower despite 88-90% acceptance; the author blames draft-evaluation cost on a tight card. On the PR build, spec 3 and 4 fell below plain (40.89 and 32.52). llama.cpp n-max 1/2/3 gave 28.30/25.77/23.93 tok/s — [DEV Community 8GB Lab](https://dev.to/8gblab/qwen4-35b-a3b-hits-5122-toks-on-8gb-vram-the-official-strata-release-beat-the-pr-trial-49ed)
- Partial RAM offload: pbz134 saw roughly the same speed with the old MTP at 60% acceptance when the model was partly in RAM — [HF discussion #66](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/66)
- No change: itobey (RTX 3090) stayed at about 130 tok/s before and after the update with verified hashes. An RTX 3090 Reddit user with ISTA-DASLab files saw no speedup and one slower version. Some Unsloth-quant users did better with the old layer — [HF discussion #66](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/66); [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- Separate-file memory pressure: on a 16GB M4, the 2GB separate MTP file gave no speedup even with similar acceptance, while grafting it in did; on B200 the separate file was faster — [note.com Hack-Log](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- Mac/Ollama: on an M5 Max 128GB with Ollama 0.40.21, Q4_K_M, thinking off, drafting off was 12-14% faster than the stock 4 drafts (95.6 vs. 84.1 tok/s at about 2.3K prompt; 92.8 vs. 82.1 at about 23K). Stock acceptance was about 25% — [Yo Motherboard, 2026-12-04](https://yomotherboard.com/does-multi-token-prediction-make-qwen-4-faster-on-a-macbook/)
- Non-English: Japanese text acceptance was 35-52%, with no benefit and sometimes slowdown — [note.com Hack-Log](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- Windows-specific: no Windows-specific MTP reports were found.

### Inferences
- The two most common failure modes are (1) MTP's extra VRAM (about 0.9 GB for 1 draft per ComputingForGeeks) pushing experts or KV to CPU, and (2) draft depths of 3-4 on low-acceptance text. The Yo Motherboard test predates the Dec 7 head, so Mac results may have shifted.

### Gaps
- No data on Windows-specific behavior, or on pure CPU-only inference with MTP for this model.

## Is there consensus on the realistic speedup range?

### Takeaway
There is an informal consensus, not a formal one. Expect roughly +5-25% single-user decode on consumer GPUs with the updated head and model fully on GPU, about 1.3-1.6x on datacenter GPUs or code-heavy output, and 0% or negative with offload, tight VRAM, multi-stream serving, or prose and non-English text. "2x" is not supported.

### Cited Findings
- Unsloth B200: 1.51x (built-in) and 1.63x (Q8_0 file) — [HF discussion #66](https://huggingface.co/unsloth/Qwen4-35B-A3B-GGUF/discussions/66)
- Model card, as quoted by MindStudio: 1.1-1.3x on H200 — [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf)
- RTX 4090 llama.cpp: +6% to +13% — [ComputingForGeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/)
- Strata: +6-13% from the head update across GPUs — [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)
- One search summary describes the overall range as roughly 4-25% in most reports and up to about 60% on some hardware (aggregated from the sources above) — [MindStudio](https://www.mindstudio.ai/blog/qwen4-35b-a3b-mtp-speedup-gguf); [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en)
- The common advice across sources is to check the draft acceptance rate in logs, use 1-3 drafts (3 for code), avoid MTP for multi-user serving, and measure on your own workload — [ComputingForGeeks](https://computingforgeeks.com/run-qwen4-35b-a3b-locally/); [note.com](https://note.com/hacklog_stealth/n/nfb45039dbf06?hl=en); [pasqualepillitteri.it](https://pasqualepillitteri.it/en/news/40583/qwen4-35b-new-mtp-weights-update)

### Inferences
- Viral "2x" or "huge TPS boost" framing likely conflates the MTP-vs-off ratio on datacenter hardware with the much smaller new-head-vs-old-head gain, and generalizes from code or JSON prompts.

### Gaps
- No official Qwen speed benchmark exists for the Dec 7 head. No llama.cpp maintainer benchmark was found. Platform-level sentiment from X, Reddit, HN and YouTube could not be measured directly.
