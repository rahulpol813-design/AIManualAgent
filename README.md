# 🤖 AIManualAgent — Conversational Product Manual Assistant

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)
![Microsoft Foundry](https://img.shields.io/badge/Microsoft_Foundry-Prompt_Agent-0078D4?style=for-the-badge&logo=microsoftazure)
![Azure AI Search](https://img.shields.io/badge/Azure_AI_Search-Vector_Tool-0089D6?style=for-the-badge&logo=microsoftazure)
![Entra ID](https://img.shields.io/badge/Auth-Entra_ID_(Passwordless)-2EA44F?style=for-the-badge&logo=microsoft)
![Conversations](https://img.shields.io/badge/Chat-Multi--Turn_Memory-FF6F00?style=for-the-badge)

> **Turn static 100-page PDF manuals into an intelligent, conversational support engineer.** Ask questions in plain English, Hindi, Spanish, or Arabic, ask follow-up questions naturally, and get instant, step-by-step answers grounded strictly in your product documentation.

---

## 🧭 Table of Contents

- [🌟 About AIManualAgent: Problems Solved, Value & Cost-Effectiveness](#-about-aimanualagent-problems-solved-value--cost-effectiveness)
- [🚀 Key Features](#-key-features)
- [📐 Software Architecture Document (SAD)](#-software-architecture-document-sad)
- [🏗️ High-Level Design (HDD)](#️-high-level-design-hdd)
- [🛠️ Tech Stack](#️-tech-stack)
- [📂 Project Structure](#-project-structure)
- [🔍 Step-by-Step: Configure & Vectorize Manuals in Azure AI Search](#-step-by-step-configure--vectorize-manuals-in-azure-ai-search)
- [⚡ Quick Start Setup (Foundry Agent & .NET API)](#-quick-start-setup-foundry-agent--net-api)
- [📡 API Endpoints & Live Examples](#-api-endpoints--live-examples)
- [💡 Developer & Cost-Optimization Tips](#-developer--cost-optimization-tips)

---

## 🌟 About AIManualAgent: Problems Solved, Value & Cost-Effectiveness

**AIManualAgent** transforms dense, 100+ page technical product manuals into an instant, conversational support engineer powered by **Microsoft Foundry Prompt Agents** and **Azure AI Search**.

### 🧩 What Problems Does It Solve?

* 📄 **Manual Search Fatigue (`Ctrl+F` Blind Spots):** Technicians on the floor waste critical downtime skimming PDFs or missing answers because they search for *"pump won't spin"* instead of the manual's exact term (*"Locked Rotor"*). Semantic vector search retrieves the right procedure by meaning, not exact keywords.
* 🧠 **Context Amnesia in Basic Q&A Bots:** Traditional search bots treat every question in isolation. By persisting thread state via Foundry **`ConversationId`**, users can ask natural follow-ups (*"What safety step comes before opening that cover?"*) without repeating error codes or equipment names.
* 🌐 **Language Barriers on the Field:** Global support teams and end users often struggle with English-only manuals. **AIManualAgent** natively detects and responds in **English, Hindi, Spanish, and Arabic** directly from a single English vector index.
* 🛡️ **Unsafe AI Hallucinations:** Generic LLMs guess when a manual lacks an answer—a major hazard for pressurized or high-voltage equipment. Strict tool-first grounding and safety-ordering rules ensure answers come exclusively from verified manual excerpts.

### 🚀 Why Is It Useful?

* ⚡ **Actionable, Safety-First Troubleshooting:** Converts wall-of-text paragraphs into clear, numbered repair procedures with electrical and pressure-relief warnings placed *before* disassembly steps.
* 🔄 **Seamless Multi-Turn & "New Chat" Lifecycle:** Remembers ongoing troubleshooting context across turns while letting users start a clean, isolated session anytime by omitting `conversationId`.
* 🪶 **Stateless, Cloud-Ready .NET 10 API:** Keeps zero session state in server RAM—allowing multiple concurrent users and horizontal scaling out of the box.
* 🧹 **Production-Clean Responses:** Automatically extracts the detected ISO language code and strips raw internal citation markers (`【4:0†source】`) from answer text while returning structured source metadata in the JSON payload.
* 🔐 **Zero-Secret Security:** Authenticates via passwordless **Microsoft Entra ID (`DefaultAzureCredential`)**, eliminating API key rotation and credential leaks.

### 💸 How Is It Cost-Effective?

* 🆓 **Zero-Cost Search Hosting Option:** Runs directly on Azure AI Search's **Always-Free (`F`) tier**, querying `text-embedding-3-small` vectors with zero monthly search hosting fees.
* 🎯 **Single-Pass Token Efficiency:** Attaches the search index directly as a Foundry **Tool** using pure vector/hybrid retrieval—avoiding multi-subquery reasoning loops and cutting LLM token usage by **2×–4×**.
* 💤 **Zero Idle Compute Charges:** Both the **Microsoft Foundry Agent Service** and Pay-As-You-Go model deployments incur **$0 / ₹0** while idle—you only pay per active question.
* ✂️ **No Extra Translation Service Fees:** Leverages the LLM's native multilingual capabilities instead of paying for a separate translation API hop on every request.

---

## 🚀 Key Features

| Feature | Why It Matters |
| :--- | :--- |
| 💬 **Multi-Turn Chatbot Memory** | Ask *"What does E05 mean?"* and follow up with *"What safety step must I do before opening that cover?"*—Microsoft Foundry automatically preserves thread history via `ConversationId`. |
| 🆕 **Clean "New Chat" Isolation** | Omit `conversationId` (or send `null`) to mint a fresh thread immediately, preventing previous troubleshooting topics from bleeding into new questions. |
| 🌍 **Native Multilingual Support & Detection** | Automatically detects and responds in **English (`en`)**, **Hindi (`hi`)**, **Spanish (`es`)**, and **Arabic (`ar`)** natively without an external translation layer, returning the detected ISO code in `language`. |
| ♻️ **Direct Vector Index Integration** | Attaches directly to your **Azure AI Search** index via Foundry **Tools**, querying `text-embedding-3-small` vectors with zero search overhead. |
| 👥 **Stateless Multi-User Scale** | The .NET API holds zero in-memory user state. Concurrent users receive isolated Foundry `ConversationId` threads with zero collisions on the server. |
| 🔐 **Passwordless Entra ID Auth** | Uses `DefaultAzureCredential()`—no API keys stored in configuration files or source control. |
| 🧹 **Clean Answers & Citations** | Automatically strips raw internal `【4:0†source】` markers from the answer text while returning structured document references in `sources`. |
| 🛡️ **Strict Hallucination Guardrail** | Refuses to guess or fabricate instructions when a question falls outside the product manual. |

---

## 📐 Software Architecture Document (SAD)

### 1.1 Purpose & Scope

**AIManualAgent** provides a lightweight, conversational Retrieval-Augmented Generation (RAG) API over product technical manuals. It decouples document indexing and conversational memory from the application tier by delegating retrieval, grounding, and thread management to **Microsoft Foundry** and **Azure AI Search**.

| In Scope | Out of Scope (Enterprise Extensions) |
| :--- | :--- |
| Stateless .NET 10 Minimal API (`POST /api/v1/manuals/query`) | Custom frontend web/mobile UI implementation |
| Automated PDF chunking & integrated vectorization in Azure AI Search | Real-time streaming ingestion pipelines / Event Grid triggers |
| Semantic & hybrid vector search grounded strictly in manual chunks | Custom fine-tuned domain models |
| Multi-turn conversation state managed via Foundry `ConversationId` | Long-term relational chat analytics warehouse |
| Native multilingual Q&A (`en`, `hi`, `es`, `ar`) + ISO language detection | External neural machine translation middleware |
| Passwordless RBAC authentication via Microsoft Entra ID | API Management (APIM) gateway & VNet Private Endpoints |

### 1.2 Architectural Style & Key Decisions

* **Thin-Orchestrator / Agentic Backend Pattern:** Instead of implementing custom chunking, query rewriting, deduplication, and prompt memory in C#, the API acts as a thin, stateless orchestrator (`AgentOrchestrator`) over a managed Microsoft Foundry Prompt Agent.
* **Server-Side Thread State (`ConversationId`):** Conversation history is stored and managed inside Microsoft Foundry Conversations rather than server memory or Redis, allowing horizontal API scaling with zero sticky-session requirements.
* **Integrated Vectorization Pipeline:** Azure AI Search handles document cracking, chunking, embedding generation (`text-embedding-3-small`), and index population natively via an indexer + integrated vectorizer—ensuring the exact same embedding model is used at both indexing and query time.
* **Zero-Secret Identity Model:** All service-to-service calls between the .NET API, Microsoft Foundry, and Azure AI Search authenticate via **Microsoft Entra ID** (`DefaultAzureCredential` and Managed Identities), eliminating static secrets from `appsettings.json` and source control.

### 1.3 System Context Diagram

```text
  👤 Technician / Client App (Web, Mobile, or .http Test Runner)
        │
        │  HTTPS / JSON  (POST /api/v1/manuals/query)
        ▼
┌───────────────────────────────────────────────────────────────────────────┐
│                   AIManualAgent (.NET 10 Minimal API)                     │
│  • Input validation & debugger-safe cancellation handling                 │
│  • Stateless AgentOrchestrator (Conversation routing & output sanitizing) │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │  Entra ID (DefaultAzureCredential)
                                    ▼
┌───────────────────────────────────────────────────────────────────────────┐
│                     Microsoft Foundry Agent Service                       │
│  • Prompt Agent (<your-agent-name>) + Chat LLM (<your-chat-deployment>)   │
│  • Conversation Thread Store (Isolated multi-turn memory per session)     │
│  • Grounding & Safety Guardrails (System Instructions)                    │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │  Attached Azure AI Search Tool
                                    ▼
┌───────────────────────────────────────────────────────────────────────────┐
│                         Azure AI Search Service                           │
│  • Vector Index (<your-search-index-name>)                                │
│  • Integrated Vectorizer (<your-embedding-deployment>)                    │
└───────────────────────────────────▲───────────────────────────────────────┘
                                    │  Offline Indexing Pipeline
                        ┌───────────┴───────────┐
                        │  Azure Blob Storage   │
                        │  (Product Manual PDFs)│
                        └───────────────────────┘
```

### 1.4 Quality Attributes & Non-Functional Requirements

| Attribute | Architectural Implementation |
| :--- | :--- |
| **Security** | Passwordless Entra ID authentication (`DefaultAzureCredential`), RBAC least-privilege roles (`Azure AI User`, `Search Index Data Reader`), and local secrets isolated via .NET User Secrets. |
| **Scalability** | Completely stateless web tier; any number of API instances can serve concurrent users because thread state lives in Foundry Conversations. |
| **Reliability & Safety** | Grounding guardrails prevent out-of-scope fabrication; system instructions enforce placing electrical/pressure safety precautions prior to disassembly steps. |
| **Cost Efficiency** | Compatible with Azure AI Search Free (`F`) tier, single-pass vector retrieval (no multi-hop query planner overhead), and pay-per-token serverless LLM inference. |

---

## 🏗️ High-Level Design (HDD)

### 2.1 Component Architecture

```text
┌──────────────────────────────────────────────────────────────────────────┐
│                     ASP.NET Core Minimal API Layer                       │
│  GET /health   │   GET /api/v1/manuals/languages   │   POST /.../query   │
└────────────────────────────────────┬─────────────────────────────────────┘
                                     │ injects IRagOrchestrator
                                     ▼
┌──────────────────────────────────────────────────────────────────────────┐
│                 AgentOrchestrator (Core/Services)                        │
│  1. Resolve ConversationId (Create new thread if null, else reuse)       │
│  2. Build scoped prompt (applies optional [Target Manual: <title>])      │
│  3. Invoke ProjectResponsesClientForAgent(<agent-name>, conversationId)  │
│  4. Parse [LANG:xx] prefix & strip raw 【x:y†source】 markers            │
│  5. Extract structured SourceCitation items from response annotations    │
└──────────────┬───────────────────────────────────────────┬───────────────┘
               │ uses                                      │ binds
               ▼                                           ▼
┌──────────────────────────────────────────┐ ┌─────────────────────────────┐
│        Azure.AI.Projects SDK             │ │    FoundryAgentOptions      │
│  • AIProjectClient                       │ │  • Endpoint                 │
│  • ProjectConversationsClient            │ │  • AgentName                │
│  • ProjectResponsesClient                │ │  • SupportedLanguages       │
└──────────────────────────────────────────┘ └─────────────────────────────┘
```

### 2.2 Core Data Flows

#### Flow A: Offline Manual Ingestion & Vectorization (Azure AI Search)
1. **Upload:** An administrator uploads product manual files (PDF, DOCX, or Markdown) into `<your-manuals-container>` in **Azure Blob Storage**.
2. **Document Cracking & Chunking:** The Azure AI Search Indexer reads the blobs and uses the built-in **Split skill** to segment documents into overlapping text chunks (e.g., `1024` characters with `128`-character overlap) so procedures are not cut mid-step.
3. **Integrated Vectorization:** During indexing, the **Azure OpenAI Embedding skill** sends each chunk to `<your-embedding-deployment>` (`text-embedding-3-small`) and writes the resulting `1536`-dimension vector alongside the chunk text and metadata into `<your-search-index-name>`.
4. **Query-Time Vectorization:** When the agent searches the index at runtime, Azure AI Search automatically uses the same **Integrated Vectorizer** to convert the agent's search query into a `1536`-dimension vector for cosine similarity matching.

#### Flow B: Runtime Conversational Query Pipeline
1. **Request Ingress:** Client sends `POST /api/v1/manuals/query` with `question`, optional `manualTitle`, and optional `conversationId`.
2. **Thread Resolution:**
   * If `conversationId` is `null` or whitespace, `AgentOrchestrator` calls `_conversationsClient.CreateProjectConversationAsync()` to mint a new Foundry conversation ID.
   * If `conversationId` is provided, `AgentOrchestrator` reuses that ID so Foundry injects prior turns automatically.
3. **Agent Grounding & Retrieval:** `ProjectResponsesClient` invokes `<your-agent-name>`. The agent queries `<your-search-index-name>` via its attached Azure AI Search tool, synthesizes an answer strictly from the retrieved chunks, and prepends `[LANG:<iso-code>]`.
4. **Sanitization & Response:** `AgentOrchestrator` extracts the ISO language code, strips raw internal citation markers (`【4:0†source】`), maps any citation annotations into `SourceCitation` records, and returns `200 OK` with `QueryResponse`.

### 2.3 Multi-Turn & "New Chat" Lifecycle

```text
  [Turn 1 — Start Chat]     conversationId: null       ──► Mints "conv_101" ──► Answers E05 error
  [Turn 2 — Follow-Up]      conversationId: "conv_101" ──► Reuses "conv_101" ──► Resolves "that cover" = E05 volute cover
  [Turn 3 — Click New Chat] conversationId: null       ──► Mints "conv_102" ──► Fresh context for Pressure Sensor
```

### 2.4 Core Contracts & DTOs (`Core/Models/ApiDtos.cs`)

* **`QueryRequest`:** `(string Question, string? ManualTitle = null, string? Language = null, int? TopN = null, string? ConversationId = null)`
* **`QueryResponse`:** `(string Language, string Answer, IReadOnlyList<SourceCitation> Sources, string? ConversationId = null)`
* **`SourceCitation`:** `(string ChunkId, string Title, string Excerpt)`

---

## 🛠️ Tech Stack

| Layer | Technology | Purpose |
| :--- | :--- | :--- |
| **Backend API** | **.NET 10 / ASP.NET Core Minimal APIs** | Lightweight, high-throughput HTTP endpoints + OpenAPI 3.1 spec |
| **Agent SDK** | **`Azure.AI.Projects` & `OpenAI.Responses`** | Connects to pre-deployed Foundry agents & manages conversation threads |
| **Authentication** | **`Azure.Identity` (`DefaultAzureCredential`)** | Passwordless Entra ID authentication (Azure CLI, Visual Studio, or Managed Identity) |
| **Knowledge Tool** | **Azure AI Search** | Integrated vectorization & semantic vector retrieval over manual chunks |
| **LLM & Embeddings** | **Azure OpenAI (`gpt-4.1-mini`, `text-embedding-3-small`)** | Multilingual reasoning, grounding, and 1536-dim vector embeddings |

---

## 📂 Project Structure

```text
AIManualAgent/
├── .gitignore                          # Excludes bin/, obj/, .vs/, and local user files
├── AIManualAgent.sln                   # Visual Studio Solution
├── README.md                           # Project documentation (SAD, HDD & Setup)
│
└── AIManual.Api/                       # .NET 10 Web API Project
    ├── Core/
    │   ├── Interfaces/
    │   │   └── IRagOrchestrator.cs     # Orchestrator service contract
    │   ├── Models/
    │   │   └── ApiDtos.cs              # QueryRequest, QueryResponse, SourceCitation
    │   ├── Options/
    │   │   └── FoundryAgentOptions.cs  # Strongly-typed FoundryAgent configuration
    │   └── Services/
    │       └── AgentOrchestrator.cs    # Foundry Agent + Conversation thread orchestrator
    │
    ├── Properties/
    │   └── launchSettings.json         # Local HTTP (5022) & HTTPS launch profiles
    ├── AIManual.Api.csproj             # Project dependencies (Azure.AI.Projects, Azure.Identity)
    ├── AIManual.Api.http               # Ready-to-run multi-turn & multilingual HTTP tests
    ├── appsettings.json                # Non-sensitive default configuration schema
    └── Program.cs                      # DI wiring & Minimal API endpoints
```

---

## 🔍 Step-by-Step: Configure & Vectorize Manuals in Azure AI Search

Follow these steps to ingest your product manual PDFs into Azure AI Search with **Integrated Vectorization** so your Foundry Agent can perform semantic vector queries at runtime.

### Prerequisites for Indexing
* An **Azure Storage Account** (`<your-storage-account>`) with a Blob container (`<your-manuals-container>`).
* An **Azure AI Search** service (`<your-ai-search-service>`) with **System-assigned Managed Identity** enabled (**Settings $\rightarrow$ Identity $\rightarrow$ Status: On**).
* An **Azure OpenAI / Microsoft Foundry** resource (`<your-openai-resource>`) with an embedding model deployed (`<your-embedding-deployment>`, e.g., `text-embedding-3-small`).

### Step 1: Grant Managed Identity Permissions
Before running the wizard, allow `<your-ai-search-service>` to read your PDFs and call your embedding model without API keys:
1. **Blob Storage Access:** Open `<your-storage-account>` $\rightarrow$ **Access Control (IAM)** $\rightarrow$ **Add role assignment** $\rightarrow$ assign **Storage Blob Data Reader** to the managed identity of `<your-ai-search-service>`.
2. **Embedding Model Access:** Open `<your-openai-resource>` $\rightarrow$ **Access Control (IAM)** $\rightarrow$ **Add role assignment** $\rightarrow$ assign **Cognitive Services OpenAI User** to the managed identity of `<your-ai-search-service>`.

### Step 2: Upload Product Manuals to Blob Storage
1. Open `<your-storage-account>` in the Azure Portal $\rightarrow$ **Containers** $\rightarrow$ open or create `<your-manuals-container>`.
2. Upload your product manual PDF(s) (e.g., `ProductManual.pdf`).

### Step 3: Run the "Import and Vectorize Data" Wizard
1. Navigate to **`<your-ai-search-service>`** in the Azure Portal and click **Import and vectorize data** on the **Overview** page.
2. **Choose Data Source:** Select **Azure Blob Storage** $\rightarrow$ **RAG**.
3. **Configure Your Azure Blob Storage Connection:**
   * **Subscription:** `<your-subscription>`
   * **Storage account:** `<your-storage-account>`
   * **Blob container:** `<your-manuals-container>`
   * **Authenticate using managed identity:** Check this box (select **System-assigned**).
   * Click **Next**.
4. **Vectorize Your Text:**
   * **Kind:** Select **Azure OpenAI**.
   * **Subscription:** `<your-subscription>`
   * **Azure OpenAI service:** `<your-openai-resource>`
   * **Model deployment:** Select `<your-embedding-deployment>` (e.g., `text-embedding-3-small`).
   * **Authentication type:** Select **System-assigned managed identity**.
   * Acknowledge the billing notice and click **Next**.
5. **Vectorize and Enrich Your Images (Optional):**
   * Leave **Generate verbal descriptions of images** unchecked unless your manuals rely heavily on unlabeled diagrams (avoids extra Azure AI Vision charges). Click **Next**.
6. **Advanced Settings (Chunking & Schedule):**
   * **Chunk size:** Set to `1024` characters (keeps multi-step troubleshooting blocks together).
   * **Chunk overlap:** Set to `128` characters (preserves context across chunk boundaries).
   * **Indexer schedule:** Select **Once** for static manuals (or **Daily** if you periodically upload revised manuals).
   * Click **Next**.
7. **Review and Create:**
   * Enter **`<your-search-index-name>`** as the object name prefix.
   * Click **Create** to provision the data source, skillset, vector index, integrated vectorizer, and indexer automatically.

### Step 4: Verify Vector Index Creation
1. In `<your-ai-search-service>`, go to **Indexers** $\rightarrow$ `<your-search-index-name>-indexer` and wait until **Status** shows **Success** (verify `Documents Succeeded > 0`).
2. Go to **Indexes** $\rightarrow$ `<your-search-index-name>` $\rightarrow$ **Fields** and confirm these fields exist:
   * `chunk_id` (`Edm.String`, Key)
   * `parent_id` (`Edm.String`, Filterable)
   * `title` (`Edm.String`, Searchable, Filterable)
   * `chunk` (`Edm.String`, Searchable)
   * `text_vector` (`Collection(Edm.Single)`, Searchable, Dimensions: `1536`, Vector Profile linked to `<your-vectorizer-name>`)
3. Open **Search Explorer** on `<your-search-index-name>` and click **Search** to verify chunked manual text and `text_vector` arrays are populated.

### Step 5: Grant Your Foundry Project Access to the Search Index
1. Open `<your-ai-search-service>` $\rightarrow$ **Settings** $\rightarrow$ **Keys** and ensure **API access control** is set to **Both** (or **Role-based access control**).
2. Open `<your-ai-search-service>` $\rightarrow$ **Access Control (IAM)** $\rightarrow$ assign **Search Index Data Reader** and **Search Service Contributor** to the system-assigned managed identity of **`<your-foundry-project>`**.

---

## ⚡ Quick Start Setup (Foundry Agent & .NET API)

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* Visual Studio 2022/2026 (or VS Code with C# Dev Kit)
* An active **Microsoft Foundry Project** (`<your-foundry-project>`) and the vectorized **Azure AI Search** index (`<your-search-index-name>`) created above.

### Step 1: Configure the Prompt Agent in Microsoft Foundry Portal
1. Open **`<your-foundry-project>`** in the **Microsoft Foundry Portal** $\rightarrow$ **Agents** $\rightarrow$ create or open **`<your-agent-name>`** using **`<your-chat-deployment>`** (e.g., `gpt-4.1-mini`).
2. **Attach Your Vector Index:**
   * Go to **Tools** $\rightarrow$ **Add** $\rightarrow$ **Azure AI Search**.
   * Select your **`<your-ai-search-connection>`** and **`<your-search-index-name>`**.
   * Set **Query type** to **`Vector`** or **`Hybrid (vector + keyword)`** (avoids semantic ranker surcharges).
3. **Set System Instructions:**
   ```text
   You are a technical product support assistant. Your sole job is to answer user questions accurately using the attached product manual knowledge base.

   Follow these rules strictly:
   1. Tool-First Grounding: Always search the attached Azure AI Search tool before answering. Base your response strictly on the retrieved manual excerpts. Never use outside knowledge, assumptions, or general advice.
   2. Same-Language Response: Automatically detect the language of the user's question (supporting English, Hindi, Spanish, and Arabic) and write your entire answer in that exact same language.
   3. Manual Scoping: If the user message includes "[Target Manual: <title>]", restrict your answer strictly to excerpts matching that manual.
   4. Formatting & Safety Order: Present setup and troubleshooting procedures as concise, numbered steps. Always place electrical, pressure, or physical safety precautions before any disassembly steps.
   5. Out-of-Scope Guardrail: If the retrieved manual excerpts do not contain the answer, do not guess or extrapolate. Reply in the user's language with the localized equivalent of: "I could not find this information in the provided product manual."
   6. Language Tag Prefix: Always begin your response on the very first line with [LANG:<code>] using the two-letter ISO 639-1 code of the detected user language (e.g., [LANG:en], [LANG:hi], [LANG:es], [LANG:ar]), followed by a newline and your answer.
   ```
4. Click **Save** on the agent.

### Step 2: Sign In Locally (Passwordless Entra ID)
Because `AgentOrchestrator` uses `DefaultAzureCredential()`, sign into Azure on your development machine:
* **Visual Studio:** **Tools** $\rightarrow$ **Options** $\rightarrow$ **Azure Service Authentication** (select your Azure account), **or**
* **Terminal:** Run `az login`
* Ensure your user account has **Azure AI User** permissions on `<your-foundry-project>`.

### Step 3: Configure User Secrets
Right-click **`AIManual.Api`** $\rightarrow$ **Manage User Secrets** (keeps configuration outside your Git repository) and paste your **Foundry Project Endpoint** using placeholders replaced with your values:

```json
{
  "FoundryAgent": {
    "Endpoint": "https://<your-foundry-resource>[.services.ai.azure.com/api/projects/](https://.services.ai.azure.com/api/projects/)<your-foundry-project>",
    "AgentName": "<your-agent-name>",
    "SupportedLanguages": [ "en", "hi", "es", "ar" ]
  }
}
```

### Step 4: Run the API
Press **`Ctrl+F5`** in Visual Studio using the **`http`** profile (`http://localhost:5022`), or run via CLI:

```bash
dotnet run --project AIManual.Api --launch-profile http
```

---

## 📡 API Endpoints & Live Examples

### 1. Health Check

```http
GET http://localhost:5022/health
```

```json
{
  "status": "healthy"
}
```

### 2. List Supported Languages

```http
GET http://localhost:5022/api/v1/manuals/languages
```

```json
{
  "supportedLanguages": ["en", "hi", "es", "ar"]
}
```

### 3. Multi-Turn Conversational Q&A (`POST /api/v1/manuals/query`)

#### 🟢 Turn 1 — Start a New Chat (`conversationId: null`)

**Request:**
```json
{
  "question": "What does error code E05 mean and how do I fix it?",
  "conversationId": null
}
```

**Response (`200 OK`):**
```json
{
  "language": "en",
  "answer": "E05 means Locked Rotor / Over-Current. The manual identifies a jammed impeller or a failing motor bearing as possible causes.\n\n1. Disconnect AC power and relieve system pressure to 0 PSI.\n2. Open the volute cover and clear any debris from the impeller vanes.\n3. Spin the shaft manually to confirm it rotates freely.",
  "sources": [],
  "conversationId": "<generated-conversation-id>"
}
```

#### 🔵 Turn 2 — Ask a Follow-Up Question (Pass Back `conversationId`)

**Request:**
```json
{
  "question": "What if the shaft still does not spin freely after clearing the vanes?",
  "conversationId": "<generated-conversation-id>"
}
```

**Response (`200 OK`):**
```json
{
  "language": "en",
  "answer": "If the shaft still does not rotate freely after clearing debris from the impeller vanes, the manual indicates a failing motor bearing, and the motor assembly must be serviced or replaced.",
  "sources": [],
  "conversationId": "<generated-conversation-id>"
}
```

#### 🇮🇳 Multilingual Query Example (Hindi)

**Request:**
```json
{
  "question": "पावर आउटेज के बाद मैं प्रेशर सेंसर को फिर से कैसे कैलिब्रेट करूं?",
  "conversationId": null
}
```

**Response (`200 OK`):**
```json
{
  "language": "hi",
  "answer": "पावर आउटेज के बाद प्रेशर सेंसर को फिर से कैलिब्रेट करने के लिए:\n1. सुनिश्चित करें कि पंप का आउटलेट वाल्व बंद है और दबाव शून्य है।\n2. कैलिब्रेट बटन को 5 सेकंड तक दबाकर रखें जब तक कि एलईडी एम्बर रंग में न चमकने लगे।\n3. शून्य-बिंदु कैलिब्रेशन की पुष्टि करने के लिए Enter दबाएं।",
  "sources": [],
  "conversationId": "<new-generated-conversation-id>"
}
```

---

## 💡 Developer & Cost-Optimization Tips

* **🔗 Chaining Requests in Visual Studio `.http` Files:** Use strict JSONPath syntax with `$.` to pass `conversationId` from Turn 1 into Turn 2:
  ```http
  # @name turn1
  POST {{AIManual.Api_HostAddress}}/api/v1/manuals/query
  Content-Type: application/json

  {
    "question": "What does error code E05 mean?",
    "conversationId": null
  }

  ### Turn 2
  POST {{AIManual.Api_HostAddress}}/api/v1/manuals/query
  Content-Type: application/json

  {
    "question": "What safety step comes before opening that cover?",
    "conversationId": "{{turn1.response.body.$.conversationId}}"
  }
  ```
* **🐞 Breakpoint-Safe Debugging:** `Program.cs` passes `CancellationToken.None` when `Debugger.IsAttached` is `true`, so pausing on breakpoints in `AgentOrchestrator` will never abort your Azure request.
* **💰 Keeping Search Costs Minimal:** Use **`Vector`** or **`Hybrid (vector + keyword)`** query mode under **Tools $\rightarrow$ Azure AI Search** rather than Semantic Ranker if running on the Azure AI Search Free (`F`) tier.