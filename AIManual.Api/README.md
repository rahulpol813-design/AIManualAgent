# 📘 AIManual QA — Intelligent Multilingual Product Manual Assistant

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)
![Azure OpenAI](https://img.shields.io/badge/Azure_OpenAI-gpt--4.1--mini_%7C_gpt--luna-0078D4?style=for-the-badge&logo=microsoftazure)
![Azure AI Search](https://img.shields.io/badge/Azure_AI_Search-Semantic_Vector-0089D6?style=for-the-badge&logo=microsoftazure)
![Azure AI Translator](https://img.shields.io/badge/Azure_AI_Translator-Multilingual-50E6FF?style=for-the-badge&logo=microsoftazure)
![Tests](https://img.shields.io/badge/xUnit-4_Modules_Verified-2EA44F?style=for-the-badge&logo=checkmarx)

> **Stop flipping through 100-page PDF manuals.** Ask questions in plain English, Hindi, Spanish, or dozens of other languages and get instant, step-by-step answers grounded strictly in your product documentation—complete with exact source citations.

---

## 🧭 Table of Contents

- [✨ What is AIManual QA?](#-what-is-aimanual-qa)
- [🚀 Key Features](#-key-features)
- [🔄 How It Works (Step-by-Step)](#-how-it-works-step-by-step)
- [🧱 The 4 Core Modules](#-the-4-core-modules)
- [🛠️ Tech Stack](#️-tech-stack)
- [📂 Project Structure](#-project-structure)
- [⚡ Quick Start Setup](#-quick-start-setup)
- [📡 API Endpoints & Live Examples](#-api-endpoints--live-examples)
- [🧪 Running the Test Suite](#-running-the-test-suite)
- [💡 Developer & Debugging Tips](#-developer--debugging-tips)

---

## ✨ What is AIManual QA?

When a piece of industrial hardware (such as the **SmartPump X200**) flashes a red warning light or an `E04` error code, technicians and customers do not have time to scroll through lengthy PDF manuals or guess the exact keywords used by the author.

**AIManual QA** is a stateless, high-performance **Retrieval-Augmented Generation (RAG)** Web API built on **.NET 10**. It acts as an intelligent technical support engineer that:
1. **Understands your question** in your native language.
2. **Finds the exact paragraphs** in the manual by *meaning*—not just exact word matches.
3. **Removes duplicate or overlapping text** so the AI sees only clean, high-value context.
4. **Writes a clear, cited answer** using *only* facts from the manual (never guessing or making things up).

---

## 🚀 Key Features

| Feature | Why It Matters |
| :--- | :--- |
| 🌍 **Automatic Multilingual Round-Trip** | Ask in **Hindi**, **Spanish**, **Arabic**, or **English**. Queries are auto-detected, normalized to English for peak search accuracy, and both the final answer and source excerpts are translated back into your language. |
| 💰 **Zero-Cost English Fast-Path** | When a user asks a question in English, the translation layer short-circuits automatically—saving API calls and latency. |
| 🧠 **Semantic Vector Search** | Searches by *intent and meaning* using `text-embedding-3-small` vectors in Azure AI Search. Asking about a *"blackout"* still finds sections written about a *"power outage"*. |
| ✂️ **3-Layer Anti-Overlap Engine** | Eliminates repetitive search snippets using score filtering, contiguous chunk stitching, and **Maximal Marginal Relevance (MMR)** diversity ranking. |
| 🛡️ **Strict Hallucination Guardrail** | If a question isn't covered in the manual (e.g., *"How do I brew espresso with this pump?"*), the API safely refuses to guess instead of fabricating instructions. |
| 🔄 **Hot-Swappable AI Models** | Switch between **`gpt-4.1-mini`** and **`gpt-luna`** (or any Azure OpenAI deployment) in configuration with **zero C# code changes**. |

---

## 🔄 How It Works (Step-by-Step)

Every question sent to `POST /api/v1/manuals/query` travels through a clean 5-stage pipeline orchestrated by `RagOrchestrator`:

```text
  👤 User Question (e.g., Hindi, Spanish, or English)
        │
        ▼
┌───────────────────────────────────────────────────────────────────────────┐
│  1️⃣  DETECT & NORMALIZE  ──►  AzureTranslatorClient (Module 1)            │
│      • Detects input language ("hi", "es", "en", etc.)                    │
│      • Translates non-English queries to English (skips if already "en")  │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │ English Query
                                    ▼
┌───────────────────────────────────────────────────────────────────────────┐
│  2️⃣  SEMANTIC RETRIEVAL  ──►  AzureAiSearchClient (Module 2)              │
│      • Queries Azure AI Search (text-embedding-3-small vectors)           │
│      • Over-fetches top-K candidate chunks from the product manual        │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │ Raw Candidate Chunks
                                    ▼
┌───────────────────────────────────────────────────────────────────────────┐
│  3️⃣  ANTI-OVERLAP FILTER ──►  ResultDeduplicator (Module 3)               │
│      • Drops low-relevance noise (< 0.35 score)                           │
│      • Merges adjacent chunks from the same manual section                │
│      • Picks top-N diverse chunks via MMR (λ = 0.7, dup cutoff = 0.88)    │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │ Clean, Non-Overlapping Excerpts
                                    ▼
┌───────────────────────────────────────────────────────────────────────────┐
│  4️⃣  GROUNDED SYNTHESIS  ──►  AzureOpenAiClient (Module 4)                │
│      • Sends ONLY clean excerpts + strict grounding rules to LLM          │
│      • Generates step-by-step answer with inline [Excerpt N] citations    │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │ Grounded English Answer + Excerpts
                                    ▼
┌───────────────────────────────────────────────────────────────────────────┐
│  5️⃣  LOCALIZE RESPONSE   ──►  AzureTranslatorClient (Module 1)            │
│      • If original language != "en", batch-translates the answer AND      │
│        all cited manual excerpts back into the user's language            │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │
                                    ▼
  📦 JSON Response (Answer + Detected Language + Cited Sources)
```

---

## 🧱 The 4 Core Modules

The codebase follows **Clean Architecture / Ports & Adapters**, isolating every Azure service behind a C# interface so each module can be tested, mocked, or swapped independently.

### 1️⃣ Module 1: Multilingual Translation (`AzureTranslatorClient` → `ITranslationClient`)
* **What it does:** Calls Azure AI Translator v3 REST API to detect the user's language and normalize queries to English. On the way out, `TranslateBatchAsync` translates both the generated answer and every cited manual snippet in a single batch network call.
* **Smart optimization:** Built-in English detection bypasses external HTTP calls whenever input is already English.

### 2️⃣ Module 2: Semantic Vector Search (`AzureAiSearchClient` → `ISearchClient`)
* **What it does:** Connects to **Azure AI Search** (`aisearchservice-uaenorth`) using `Azure.Search.Documents` to retrieve semantically similar chunks indexed with `text-embedding-3-small`.
* **Optional scoping:** Supports filtering by `ManualTitle` when multiple product manuals live in the same index.

### 3️⃣ Module 3: Anti-Overlap Deduplicator (`ResultDeduplicator` → `IResultDeduplicator`)
Raw vector searches often return overlapping paragraphs from the same page, wasting LLM tokens and cluttering citations. `ResultDeduplicator` cleans them in three passes:
1. **Confidence Cutoff (`MinScoreThreshold = 0.35`):** Discards irrelevant hits early.
2. **Contiguous Chunk Merging:** Detects consecutive chunks within the same section (`chunk_0`, `chunk_1`), trims overlapping boundary text, and stitches them into one seamless passage.
3. **Maximal Marginal Relevance (`MMR`, $\lambda = 0.7$):** Balances relevance to the question against novelty compared to already-selected chunks, blocking near-identical boilerplate above a **`0.88`** similarity threshold.

### 4️⃣ Module 4: Grounded Synthesis & Orchestration (`AzureOpenAiClient` & `RagOrchestrator`)
* **What it does:** `AzureOpenAiClient` (`IAnswerGenerator`) wraps `Azure.AI.OpenAI` with a low temperature (`0.1`) and strict system instructions requiring inline `[Excerpt N]` citations.
* **Safety guardrail:** If the retrieved chunks do not contain the answer, it returns `"I could not find this information in the provided product manual."` (localized into the user's language).

---

## 🛠️ Tech Stack

| Layer | Technology | Purpose |
| :--- | :--- | :--- |
| **Framework** | **.NET 10 / ASP.NET Core Minimal APIs** | Lightweight, high-throughput HTTP endpoints without MVC controller overhead |
| **API Docs** | **Microsoft.AspNetCore.OpenApi** | Auto-generated OpenAPI 3.1 specification at `/openapi/v1.json` |
| **LLM Synthesis** | **Azure OpenAI (`Azure.AI.OpenAI`)** | Grounded answer generation via `gpt-4.1-mini` or `gpt-luna` |
| **Vector Search** | **Azure AI Search (`Azure.Search.Documents`)** | Semantic retrieval over `text-embedding-3-small` embeddings |
| **Translation** | **Azure AI Translator (REST v3)** | Auto language detection & batch round-trip translation |
| **Testing** | **xUnit (`AIManual.Tests`)** | Isolated unit tests + live end-to-end integration tests |

---

## 📂 Project Structure

```text
AIManual/
├── AIManual.sln                        # Visual Studio Solution
├── README.md                           # Project documentation
│
├── AIManual.Api/                       # Main .NET 10 Web API Project
│   ├── Adapters/                       # External Azure SDK & HTTP implementations
│   │   ├── AzureTranslatorClient.cs    # Module 1: Azure AI Translator adapter
│   │   ├── AzureAiSearchClient.cs      # Module 2: Azure AI Search vector adapter
│   │   └── AzureOpenAiClient.cs        # Module 4: Azure OpenAI chat completion adapter
│   │
│   ├── Core/                           # Business logic, contracts & DTOs
│   │   ├── Interfaces/
│   │   │   ├── ITranslationClient.cs   # Contract for language detection & translation
│   │   │   ├── ISearchClient.cs        # Contract for semantic chunk retrieval
│   │   │   ├── IResultDeduplicator.cs  # Contract for anti-overlap filtering
│   │   │   ├── IAnswerGenerator.cs     # Contract for grounded LLM synthesis
│   │   │   └── IRagOrchestrator.cs     # Contract for end-to-end RAG workflow
│   │   ├── Models/
│   │   │   └── ApiDtos.cs              # QueryRequest, QueryResponse, SourceCitation, SearchCandidate
│   │   ├── Options/
│   │   │   ├── AzureTranslatorOptions.cs
│   │   │   ├── AzureSearchOptions.cs
│   │   │   ├── DeduplicationOptions.cs
│   │   │   └── AzureOpenAiOptions.cs
│   │   └── Services/
│   │       ├── ResultDeduplicator.cs   # Module 3: Threshold + Merge + MMR engine
│   │       └── RagOrchestrator.cs      # Module 4: 5-step multilingual RAG coordinator
│   │
│   ├── Properties/
│   │   └── launchSettings.json         # Local HTTP (5022) & HTTPS launch profiles
│   ├── AIManual.Api.http               # Ready-to-run HTTP test requests in Visual Studio
│   └── Program.cs                      # DI container wiring & Minimal API endpoints
│
└── AIManual.Tests/                     # xUnit Verification Suite
    ├── Module1_TranslatorTests.cs      # Language detection & batch translation tests
    ├── Module2_SearchTests.cs          # Live Azure AI Search vector retrieval tests
    ├── Module3_DeduplicatorTests.cs    # Offline math & MMR anti-overlap tests
    └── Module4_EndToEndRagTests.cs     # Live English, Spanish, Hindi & guardrail tests
```

---

## ⚡ Quick Start Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022/2026 (or VS Code with C# Dev Kit)
- Active Azure resources:
  - **Azure AI Translator** resource
  - **Azure AI Search** service with an indexed product manual (`SmartPump_X200_Manual.pdf`)
  - **Azure OpenAI / Microsoft Foundry** resource with `gpt-4.1-mini` (and/or `gpt-luna`) deployed

### 1. Configure Secrets (`User Secrets`)
Never commit API keys to `appsettings.json`. In Visual Studio, right-click **`AIManual.Api`** → **Manage User Secrets** (or run `dotnet user-secrets` in `AIManual.Api/`) and paste:

```json
{
  "AzureTranslator": {
    "Endpoint": "[https://api.cognitive.microsofttranslator.com/](https://api.cognitive.microsofttranslator.com/)",
    "ApiKey": "<your-azure-translator-key>",
    "Region": "uaenorth"
  },
  "AzureSearch": {
    "Endpoint": "[https://aisearchservice-uaenorth.search.windows.net](https://aisearchservice-uaenorth.search.windows.net)",
    "ApiKey": "<your-azure-search-query-key>",
    "IndexName": "<your-manual-index-name>"
  },
  "Deduplication": {
    "MinScoreThreshold": 0.35,
    "Lambda": 0.7,
    "HardDuplicateThreshold": 0.88
  },
  "AzureOpenAI": {
    "Endpoint": "https://<your-foundry-resource>[.openai.azure.com/](https://.openai.azure.com/)",
    "ApiKey": "<your-foundry-openai-key>",
    "ChatDeploymentName": "gpt-4.1-mini",
    "Temperature": 0.1,
    "MaxOutputTokens": 600
  }
}
```

### 2. Build & Run the API
1. Select the **`http`** profile in Visual Studio (listens on `http://localhost:5022`) and press **`Ctrl+F5`**, or run via CLI:
   ```bash
   dotnet run --project AIManual.Api --launch-profile http
   ```
2. Verify the server is live in your browser:
   - Health Check: `http://localhost:5022/health`
   - OpenAPI Schema: `http://localhost:5022/openapi/v1.json`

---

## 📡 API Endpoints & Live Examples

### 1. Health Check
```http
GET http://localhost:5022/health
```
**Response (`200 OK`):**
```json
{
  "status": "healthy"
}
```

### 2. Ask the Product Manual
```http
POST http://localhost:5022/api/v1/manuals/query
Content-Type: application/json
```

#### 🇺🇸 Example A: English Troubleshooting Query
**Request:**
```json
{
  "question": "How do I recalibrate the pressure sensor after a power outage?",
  "topN": 4
}
```
**Response (`200 OK`):**
```json
{
  "answer": "To recalibrate the pressure sensor after a power outage:\n1. Ensure the pump outlet valve is closed and pressure is at zero [Excerpt 1].\n2. Press and hold the Calibrate button for 5 seconds until the status LED flashes amber [Excerpt 1].\n3. Press Enter to confirm zero-point calibration [Excerpt 1].",
  "detectedLanguage": "en",
  "sources": [
    {
      "chunkId": "smartpump_sec4_2_chunk0",
      "title": "SmartPump X200 User Manual",
      "score": 0.8642,
      "excerpt": "4.2 Pressure Sensor Recalibration: After a power outage, close the outlet valve and hold the Calibrate button for 5 seconds until the LED flashes amber..."
    }
  ]
}
```

#### 🇮🇳 Example B: Hindi Query (Auto-Detected & Localized)
**Request:**
```json
{
  "question": "मेरी स्क्रीन पर E04 और लगातार लाल बत्ती दिखाई दे रही है, मुझे क्या करना चाहिए?",
  "topN": 3
}
```
**Response (`200 OK`):**
```json
{
  "answer": "यदि स्क्रीन पर त्रुटि कोड E04 और लगातार लाल बत्ती दिखाई देती है, तो यह इनलेट ब्लॉकेज या ड्राई-रन स्थिति को इंगित करता है [Excerpt 1]। पंप को बंद करें, इनलेट फ़िल्टर साफ़ करें, और रीसेट बटन दबाएँ [Excerpt 1]।",
  "detectedLanguage": "hi",
  "sources": [
    {
      "chunkId": "smartpump_sec7_1_chunk2",
      "title": "SmartPump X200 User Manual",
      "score": 0.8315,
      "excerpt": "त्रुटि E04 (लगातार लाल एलईडी): इनलेट प्रवाह अवरोध का पता चला..."
    }
  ]
}
```

#### 🚫 Example C: Out-of-Scope Hallucination Guardrail
**Request:**
```json
{
  "question": "How do I brew espresso beans using the SmartPump X200?",
  "topN": 4
}
```
**Response (`200 OK`):**
```json
{
  "answer": "I could not find this information in the provided product manual.",
  "detectedLanguage": "en",
  "sources": []
}
```

---

## 🧪 Running the Test Suite

Every module includes standalone tests in **`AIManual.Tests`**:

| Test File | Mode | What It Validates |
| :--- | :--- | :--- |
| `Module1_TranslatorTests.cs` | Live Azure | Language auto-detection, English short-circuiting, and batch translation |
| `Module2_SearchTests.cs` | Live Azure | Semantic vector retrieval from `aisearchservice-uaenorth` |
| `Module3_DeduplicatorTests.cs` | Offline Unit | Score cutoff, adjacent chunk stitching, and MMR duplicate suppression |
| `Module4_EndToEndRagTests.cs` | Live Azure | Full English, Spanish, and Hindi RAG flows + out-of-scope guardrail |

Run all tests from **Test Explorer** (`Ctrl+E, T`) in Visual Studio or via terminal:
```bash
dotnet test
```

---

## 💡 Developer & Debugging Tips

- **🔄 Comparing `gpt-4.1-mini` vs. `gpt-luna`:** Open **Manage User Secrets**, change `"ChatDeploymentName"` between `"gpt-4.1-mini"` and `"gpt-luna"`, save, and re-run `AIManual.Api.http` or `Module4_EndToEndRagTests`—no rebuild required.
- **⏱️ Debugging Breakpoints in `.http` Files:** Visual Studio's built-in `.http` runner defaults to a **20-second** request timeout. If you pause on a breakpoint while debugging, increase it via **Tools → Options → Text Editor → Rest → Request timeout** (e.g., `300` seconds).
- **🌐 Browser Testing:** Pasting `POST` URLs directly into a browser address bar returns `405 Method Not Allowed` because browsers only send `GET` requests. Use `AIManual.Api.http`, PowerShell `Invoke-RestMethod`, or add `Scalar.AspNetCore` (`app.MapScalarApiReference()`) for an interactive browser UI.