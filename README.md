# 🤖 AIManualAgent — Conversational Product Manual Assistant

> **Turn static 100-page PDF manuals into an intelligent, conversational support engineer.** Ask questions in plain English, Hindi, Spanish, or Arabic, ask follow-up questions naturally, and get instant, step-by-step answers grounded strictly in your product documentation.

## 🧭 Table of Contents

* [✨ About AIManualAgent: Problems Solved, Value & Cost-Effectiveness](#-about-aimanualagent-problems-solved-value--cost-effectiveness)

* [🚀 Key Features](#-key-features)

* [🔄 How It Works (Architecture & Chat Flow)](#-how-it-works-architecture--chat-flow)

* [🛠️ Tech Stack](#️-tech-stack)

* [📂 Project Structure](#-project-structure)

* [⚡ Quick Start Setup](#-quick-start-setup)

* [📡 API Endpoints & Live Examples](#-api-endpoints--live-examples)

* [💡 Developer & Cost-Optimization Tips](#-developer--cost-optimization-tips)

## 🌟 About AIManualAgent: Problems Solved, Value & Cost-Effectiveness

**AIManualAgent** transforms dense, 100+ page technical product manuals (such as the **SmartPump X200** guide) into an instant, conversational support engineer powered by **Microsoft Foundry Prompt Agents** and **Azure AI Search**.

---

### 🧩 What Problems Does It Solve?

* 📄 **Manual Search Fatigue (`Ctrl+F` Blind Spots):** Technicians on the floor waste critical downtime skimming PDFs or missing answers because they search for *"pump won't spin"* instead of the manual's exact term (*"Locked Rotor"*). Semantic vector search retrieves the right procedure by meaning, not exact keywords.
* 🧠 **Context Amnesia in Basic Q&A Bots:** Traditional search bots treat every question in isolation. By persisting thread state via Foundry **`ConversationId`**, users can ask natural follow-ups (*"What safety step comes before opening that cover?"*) without repeating error codes or equipment names.
* 🌐 **Language Barriers on the Field:** Global support teams and end users often struggle with English-only manuals. **AIManualAgent** natively understands and responds in **English, Hindi, Spanish, and Arabic** directly from a single English vector index.
* 🛡️ **Unsafe AI Hallucinations:** Generic LLMs guess when a manual lacks an answer—a major hazard for pressurized or high-voltage equipment. Strict tool-first grounding and safety-ordering rules ensure answers come exclusively from verified manual excerpts.

---

### 🚀 Why Is It Useful?

* ⚡ **Actionable, Safety-First Troubleshooting:** Converts wall-of-text paragraphs into clear, numbered repair procedures with electrical and pressure-relief warnings placed *before* disassembly steps.
* 🔄 **Seamless Multi-Turn & "New Chat" Lifecycle:** Remembers ongoing troubleshooting context across turns while letting users start a clean, isolated session anytime by omitting `conversationId`.
* 🪶 **Stateless, Cloud-Ready .NET 10 API:** Keeps zero session state in server RAM—allowing multiple concurrent users and horizontal scaling out of the box.
* 🧹 **Production-Clean Responses:** Automatically strips raw internal citation markers (`【4:0†source】`) from answer text while returning structured source metadata in the JSON payload.
* 🔐 **Zero-Secret Security:** Authenticates via passwordless **Microsoft Entra ID (`DefaultAzureCredential`)**, eliminating API key rotation and credential leaks.

---

### 💸 How Is It Cost-Effective?

* 🆓 **₹0 / $0 Search Hosting:** Runs directly on Azure AI Search's **Always-Free (`F`) tier** (`aisearchservice-uaenorth`), reusing existing `text-embedding-3-small` vectors with zero re-indexing or monthly search fees.
* 🎯 **Single-Pass Token Efficiency:** Attaches the search index directly as a Foundry **Tool** using pure vector/hybrid retrieval—avoiding multi-subquery reasoning loops and cutting LLM token usage by **2×–4×**.
* 💤 **Zero Idle Compute Charges:** Both the **Microsoft Foundry Agent Service** and Pay-As-You-Go model deployments (`gpt-4.1-mini` / `gpt-luna`) incur **₹0 / $0** while idle—you only pay pennies per active question.
* ✂️ **No Extra Translation Service Fees:** Leverages the LLM's native multilingual capabilities instead of paying for a separate translation API hop on every request.
## 🚀 Key Features

| Feature | Why It Matters | 
| ----- | ----- | 
| 💬 **Multi-Turn Chatbot Memory** | Ask *"What does E05 mean?"* and follow up with *"What safety step must I do before opening that cover?"*—Microsoft Foundry automatically preserves thread history via `ConversationId`. | 
| 🆕 **Clean "New Chat" Isolation** | Omit `conversationId` (or send `null`) to mint a fresh thread immediately, preventing previous troubleshooting topics from bleeding into new questions. | 
| 🌍 **Native Multilingual Support** | Understands and responds in **English (`en`)**, **Hindi (`hi`)**, **Spanish (`es`)**, and **Arabic (`ar`)** natively without an external translation layer. | 
| ♻️ **Direct Vector Index Reuse** | Attaches directly to your existing Free-tier **Azure AI Search** index (`aisearchservice-uaenorth`) via Foundry **Tools**, querying `text-embedding-3-small` vectors with **₹0 / \$0** search fees. | 
| 👥 **Stateless Multi-User Scale** | The .NET API holds zero in-memory user state. Concurrent users receive isolated Foundry `ConversationId` threads with zero collisions on the server. | 
| 🔐 **Passwordless Entra ID Auth** | Uses `DefaultAzureCredential()`—no API keys stored in configuration files or source control. | 
| 🧹 **Clean Answers & Citations** | Automatically strips raw internal `【4:0†source】` markers from the answer text while returning structured document references in `sources`. | 
| 🛡️ **Strict Hallucination Guardrail** | Refuses to guess or fabricate instructions when a question falls outside the product manual. | 

## 🔄 How It Works (Architecture & Chat Flow)

### End-to-End Request Flow

```
  👤 User / Client App (Browser, Mobile, or .http Runner)
        │
        │  POST /api/v1/manuals/query
        │  { "question": "...", "conversationId": null | "conv_..." }
        ▼
┌───────────────────────────────────────────────────────────────────────────┐
│  1️⃣  ASP.NET Core Minimal API (Program.cs)                                │
│      • Validates non-empty question & handles debugger-safe timeouts      │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │
                                    ▼
┌───────────────────────────────────────────────────────────────────────────┐
│  2️⃣  AgentOrchestrator (Core/Services/AgentOrchestrator.cs)               │
│      • If ConversationId is null ──► Calls CreateProjectConversationAsync │
│      • Scopes client to (AgentName, ConversationId)                       │
│      • Strips raw 【x:y†source】 tokens & extracts structured citations    │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │ Entra ID (DefaultAzureCredential)
                                    ▼
┌───────────────────────────────────────────────────────────────────────────┐
│  3️⃣  Microsoft Foundry Agent Service (product-manual-agent)               │
│      • Model: gpt-4.1-mini or gpt-luna                                    │
│      • Thread State: Preserves multi-turn history per ConversationId      │
│      • Grounding: Enforces system instructions & out-of-scope rules       │
└───────────────────────────────────┬───────────────────────────────────────┘
                                    │ Attached Tool
                                    ▼
┌───────────────────────────────────────────────────────────────────────────┐
│  4️⃣  Azure AI Search (aisearchservice-uaenorth — Free Tier)               │
│      • Queries existing text-embedding-3-small product manual vectors     │
└───────────────────────────────────────────────────────────────────────────┘

```

### Multi-Turn & "New Chat" Lifecycle

```
  [Turn 1 — Start Chat]     conversationId: null       ──► Mints "conv_101" ──► Answers E05 error
  [Turn 2 — Follow-Up]      conversationId: "conv_101" ──► Reuses "conv_101" ──► Resolves "that cover" = E05 volute cover
  [Turn 3 — Click New Chat] conversationId: null       ──► Mints "conv_102" ──► Fresh context for Pressure Sensor

```

## 🛠️ Tech Stack

| Layer | Technology | Purpose | 
| ----- | ----- | ----- | 
| **Backend API** | **.NET 10 / ASP.NET Core Minimal APIs** | Lightweight, high-throughput HTTP endpoints + OpenAPI 3.1 spec | 
| **Agent SDK** | **`Azure.AI.Projects` & `OpenAI.Responses`** | Connects to pre-deployed Foundry agents & manages conversation threads | 
| **Authentication** | **`Azure.Identity` (`DefaultAzureCredential`)** | Passwordless Entra ID authentication (Azure CLI, Visual Studio, or Managed Identity) | 
| **Knowledge Tool** | **Azure AI Search (`aisearchservice-uaenorth`)** | Semantic vector retrieval over product manual chunks | 
| **LLM** | **Azure OpenAI (`gpt-4.1-mini` / `gpt-luna`)** | Multilingual reasoning, grounding, and step-by-step synthesis | 

## 📂 Project Structure

```
AIManualAgent/
├── .gitignore                          # Excludes bin/, obj/, .vs/, and local user files
├── AIManualAgent.sln                   # Visual Studio Solution
├── README.md                           # Project documentation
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

## ⚡ Quick Start Setup

### Prerequisites

* [.NET 10 SDK](https://dotnet.microsoft.com/download)

* Visual Studio 2022/2026 (or VS Code with C# Dev Kit)

* An active **Microsoft Foundry Project** (`proj-ai-learning-v1`) and **Azure AI Search** service (`aisearchservice-uaenorth`) with an indexed product manual.

### Step 1: Configure the Agent in Microsoft Foundry Portal

1. Open your project (`proj-ai-learning-v1`) in the **Microsoft Foundry Portal** $\rightarrow$ **Agents** $\rightarrow$ create or open **`product-manual-agent`** using **`gpt-4.1-mini`** (or **`gpt-luna`**).

2. **Attach Your Vector Index:**

   * Go to **Tools** $\rightarrow$ **Add** $\rightarrow$ **Azure AI Search**.

   * Select **`aisearchservice-uaenorth`** and your product manual index.

   * Set **Query type** to **`Vector`** or **`Hybrid (vector + keyword)`** (keeps Free-tier search cost at **₹0 / \$0**).

3. **Set System Instructions:**

   ```
   You are a technical product support assistant for the SmartPump X200. Your sole job is to answer user questions accurately using the attached product manual knowledge base.
   
   Follow these rules strictly:
   1. Tool-First Grounding: Always search the attached Azure AI Search tool before answering. Base your response strictly on the retrieved manual excerpts. Never use outside knowledge, assumptions, or general advice.
   2. Same-Language Response: Automatically detect the language of the user's question (supporting English, Hindi, Spanish, and Arabic) and write your entire answer in that exact same language.
   3. Manual Scoping: If the user message includes "[Target Manual: <title>]", restrict your answer strictly to excerpts matching that manual.
   4. Formatting & Citations: Present setup and troubleshooting procedures as concise, numbered steps. Always place safety precautions before disassembly steps. Cite the relevant manual section inline.
   5. Out-of-Scope Guardrail: If the retrieved manual excerpts do not contain the answer, do not guess or extrapolate. Reply in the user's language with the localized equivalent of: "I could not find this information in the provided product manual."
   
   ```

4. Click **Save** on the agent.

### Step 2: Sign In Locally (Passwordless Entra ID)

Because `AgentOrchestrator` uses `DefaultAzureCredential()`, sign into Azure on your development machine:

* **Visual Studio:** **Tools** $\rightarrow$ **Options** $\rightarrow$ **Azure Service Authentication** (select your Azure account), **or**

* **Terminal:** Run `az login`

* Ensure your account has **Azure AI User / Foundry User** permissions on the Foundry project.

### Step 3: Configure User Secrets

Right-click **`AIManual.Api`** $\rightarrow$ **Manage User Secrets** (keeps configuration outside your Git repository) and paste your **Foundry Project Endpoint**:

```
{
  "FoundryAgent": {
    "Endpoint": "https://<your-resource>.services.ai.azure.com/api/projects/proj-ai-learning-v1",
    "AgentName": "product-manual-agent",
    "SupportedLanguages": [ "en", "hi", "es", "ar" ]
  }
}

```

### Step 4: Run the API

Press **`Ctrl+F5`** in Visual Studio using the **`http`** profile (`http://localhost:5022`), or run via CLI:

```
dotnet run --project AIManual.Api --launch-profile http

```

## 📡 API Endpoints & Live Examples

### 1. Health Check

```
GET http://localhost:5022/health

```

```
{
  "status": "healthy"
}

```

### 2. List Supported Languages

```
GET http://localhost:5022/api/v1/manuals/languages

```

```
{
  "supportedLanguages": ["en", "hi", "es", "ar"]
}

```

### 3. Multi-Turn Conversational Q&A (`POST /api/v1/manuals/query`)

#### 🟢 Turn 1 — Start a New Chat (`conversationId: null`)

**Request:**

```
{
  "question": "What does error code E05 mean and how do I fix it?",
  "conversationId": null
}

```

**Response (`200 OK`):**

```
{
  "language": "auto-agent",
  "answer": "E05 means Locked Rotor / Over-Current. The manual identifies a jammed impeller or a failing motor bearing as possible causes.\n\n1. Disconnect AC power and relieve system pressure to 0 PSI.\n2. Open the volute cover and clear any debris from the impeller vanes.\n3. Spin the shaft manually to confirm it rotates freely.",
  "sources": [],
  "conversationId": "conv_7f8a9b2c1d3e4f5a"
}

```

#### 🔵 Turn 2 — Ask a Follow-Up Question (Pass Back `conversationId`)

**Request:**

```
{
  "question": "What if the shaft still does not spin freely after clearing the vanes?",
  "conversationId": "conv_7f8a9b2c1d3e4f5a"
}

```

**Response (`200 OK`):**

```
{
  "language": "auto-agent",
  "answer": "If the shaft still does not rotate freely after clearing debris from the impeller vanes, the manual indicates a failing motor bearing, and the motor assembly must be serviced or replaced.",
  "sources": [],
  "conversationId": "conv_7f8a9b2c1d3e4f5a"
}

```

#### 🇮🇳 Multilingual Query Example (Hindi)

**Request:**

```
{
  "question": "पावर आउटेज के बाद मैं प्रेशर सेंसर को फिर से कैसे कैलिब्रेट करूं?",
  "conversationId": null
}

```

**Response (`200 OK`):**

```
{
  "language": "auto-agent",
  "answer": "पावर आउटेज के बाद प्रेशर सेंसर को फिर से कैलिब्रेट करने के लिए:\n1. सुनिश्चित करें कि पंप का आउटलेट वाल्व बंद है और दबाव शून्य है।\n2. कैलिब्रेट बटन को 5 सेकंड तक दबाकर रखें जब तक कि एलईडी एम्बर रंग में न चमकने लगे।\n3. शून्य-बिंदु कैलिब्रेशन की पुष्टि करने के लिए Enter दबाएं।",
  "sources": [],
  "conversationId": "conv_9e4d2a1b8c7f6e5d"
}

```

## 💡 Developer & Cost-Optimization Tips

* **🔗 Chaining Requests in Visual Studio `.http` Files:** Use strict JSONPath syntax with `$.` to pass `conversationId` from Turn 1 into Turn 2:

  ```
  # @name turn1
  POST {{AIManual.Api_HostAddress}}/api/v1/manuals/query
  ...
  # In Turn 2:
  "conversationId": "{{turn1.response.body.$.conversationId}}"
  
  ```

* **🐞 Breakpoint-Safe Debugging:** `Program.cs` automatically passes `CancellationToken.None` when `Debugger.IsAttached` is `true`, so pausing on breakpoints in `AgentOrchestrator` will never abort your Azure request.

* **💰 Staying at ₹0 / \$0 Search Cost:** Keep your Azure AI Search connection attached under **Tools** $\rightarrow$ **Azure AI Search** on the Free tier and avoid semantic ranker queries beyond the free monthly allowance.