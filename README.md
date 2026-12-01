# 🤖 AIManualAgent — Conversational Product Manual Assistant

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)
![Microsoft Foundry](https://img.shields.io/badge/Microsoft_Foundry-Prompt_Agent-0078D4?style=for-the-badge&logo=microsoftazure)
![Azure AI Search](https://img.shields.io/badge/Azure_AI_Search-Vector_Tool-0089D6?style=for-the-badge&logo=microsoftazure)
![Entra ID](https://img.shields.io/badge/Auth-Entra_ID_(Passwordless)-2EA44F?style=for-the-badge&logo=microsoft)
![Conversations](https://img.shields.io/badge/Chat-Multi--Turn_Memory-FF6F00?style=for-the-badge)

> **Turn static 100-page PDF manuals into an intelligent, conversational support engineer.** Ask questions in plain English, Hindi, Spanish, or Arabic, ask follow-up questions naturally, and get instant, step-by-step answers grounded strictly in your product documentation.

---

## 🧭 Table of Contents

- [✨ What is AIManualAgent?](#-what-is-aimanualagent)
- [🆚 Evolution: AIManual QA vs. AIManualAgent](#-evolution-aimanual-qa-vs-aimanualagent)
- [🚀 Key Features](#-key-features)
- [🔄 How It Works (Architecture & Chat Flow)](#-how-it-works-architecture--chat-flow)
- [🛠️ Tech Stack](#️-tech-stack)
- [📂 Clean Project Structure](#-clean-project-structure)
- [⚡ Quick Start Setup](#-quick-start-setup)
- [📡 API Endpoints & Live Examples](#-api-endpoints--live-examples)
- [💡 Developer & Cost-Optimization Tips](#-developer--cost-optimization-tips)

---

## ✨ What is AIManualAgent?

When a technician or customer encounters an error code like **`E05`** on the **SmartPump X200**, scrolling through dense PDF manuals wastes critical time.

**AIManualAgent** is a lightweight, stateless **.NET 10 Minimal API** powered by **Microsoft Foundry Prompt Agents**. Instead of maintaining custom chunking, deduplication, and translation plumbing in C#, your API delegates retrieval, multilingual understanding, grounded synthesis, and conversation memory directly to a pre-configured cloud agent (**`product-manual-agent`**) connected to your existing **Azure AI Search** vector index.

---

## 🆚 Evolution: AIManual QA vs. AIManualAgent

| Dimension | `AIManual QA` (v1 Custom RAG) | `AIManualAgent` (v2 Foundry Agent) |
| :--- | :--- | :--- |
| **Orchestration** | 4 custom C# modules (`Translator` $\rightarrow$ `Search` $\rightarrow$ `MMR Deduplicator` $\rightarrow$ `OpenAI`) | Single thin `AgentOrchestrator` calling Microsoft Foundry Responses API |
| **Conversation Memory** | Single-turn only (stateless per request) | **Multi-turn chatbot threads** via Foundry `ConversationId` + instant **New Chat** reset |
| **Multilingual Support** | External Azure AI Translator round-trip calls | Native `gpt-4.1-mini` / `gpt-luna` multilingual understanding & response |
| **Authentication** | Multiple API keys (`Search`, `OpenAI`, `Translator`) | **Passwordless Entra ID** (`DefaultAzureCredential`) — zero keys in config |
| **Codebase Footprint** | ~15+ adapters, options, and math helpers | **4 clean Core files** + Minimal API `Program.cs` |

---

## 🚀 Key Features

| Feature | Why It Matters |
| :--- | :--- |
| 💬 **Multi-Turn Chatbot Memory** | Ask *"What does E05 mean?"* and follow up with *"What safety step must I do before opening that cover?"*—Foundry automatically remembers the active thread via `ConversationId`. |
| 🆕 **Clean "New Chat" Isolation** | Omit `conversationId` (or send `null`) to mint a fresh thread immediately, preventing previous troubleshooting topics from bleeding into new questions. |
| 🌍 **Native Multilingual Q&A** | Supports **English (`en`)**, **Hindi (`hi`)**, **Spanish (`es`)**, and **Arabic (`ar`)** out of the box without extra translation latency or API fees. |
| ♻️ **Zero-Cost Vector Reuse** | Attaches directly to your existing Free-tier **Azure AI Search** index (`aisearchservice-uaenorth`) via Foundry **Tools**, reusing your `text-embedding-3-small` vectors with **₹0 / $0** search fees. |
| 👥 **Stateless Multi-User Scale** | Your .NET API holds zero in-memory user state. Ten concurrent users get ten isolated Foundry `ConversationId` threads with zero collisions. |
| 🧹 **Clean Answers & Citations** | Automatically strips raw internal `【4:0†source】` tokens from the answer text while returning structured document references in `sources`. |
| 🛡️ **Strict Hallucination Guardrail** | Refuses to guess when a question is outside the manual (e.g., *"How do I brew espresso with this pump?"*). |

---

## 🔄 How It Works (Architecture & Chat Flow)

### End-to-End Request Flow

```text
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

### How Multi-Turn & "New Chat" Contexts Work

```text
  [Turn 1 — Start Chat]     conversationId: null       ──► Mints "conv_101" ──► Answers E05 error
  [Turn 2 — Follow-Up]      conversationId: "conv_101" ──► Reuses "conv_101" ──► Knows "that cover" = E05 volute cover
  [Turn 3 — Click New Chat] conversationId: null       ──► Mints "conv_102" ──► Fresh context for Pressure Sensor
```

---

## 🛠️ Tech Stack

| Layer | Technology | Purpose |
| :--- | :--- | :--- |
| **Backend API** | **.NET 10 / ASP.NET Core Minimal APIs** | Lightweight, high-throughput HTTP endpoints + OpenAPI spec |
| **Agent SDK** | **`Azure.AI.Projects` & `OpenAI.Responses`** | Connects to pre-deployed Foundry agents & manages conversation threads |
| **Authentication** | **`Azure.Identity` (`DefaultAzureCredential`)** | Passwordless Entra ID authentication (Azure CLI, Visual Studio, or Managed Identity) |
| **Knowledge Tool** | **Azure AI Search (`aisearchservice-uaenorth`)** | Semantic vector retrieval over existing product manual chunks |
| **LLM** | **Azure OpenAI (`gpt-4.1-mini` / `gpt-luna`)** | Multilingual reasoning, grounding, and step-by-step synthesis |

---

## 📂 Clean Project Structure

```text
AIManualAgent/
├── .gitignore                          # Excludes bin/, obj/, .vs/, and local user files
├── AIManualAgent.sln                   # Visual Studio Solution
├── README.md                           # Project documentation
│
└── AIManual.Api/                       # .NET 10 Web API Project
    ├── Core/
    │   ├── Interfaces/
    │   │   └── IRagOrchestrator.cs     # Clean orchestrator contract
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

## ⚡ Quick Start Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022/2026 (or VS Code with C# Dev Kit)
- An active **Microsoft Foundry Project** (`proj-ai-learning-v1`) and **Azure AI Search** service (`aisearchservice-uaenorth`) with an indexed product manual.

### Step 1: One-Time Agent Setup in Microsoft Foundry Portal
1. Open your project (`proj-ai-learning-v1`) in the **Microsoft Foundry Portal** $\rightarrow$ **Agents** $\rightarrow$ create/open **`product-manual-agent`** using **`gpt-4.1-mini`** (or **`gpt-luna`**).
2. **Attach Your Existing Vectors (Zero Re-Indexing):**
   - Go to **Tools** $\rightarrow$ **Add** $\rightarrow$ **Azure AI Search**.
   - Select **`aisearchservice-uaenorth`** and your existing manual index (e.g., `product-manuals`).
   - Set **Query type** to **`Vector`** or **`Hybrid (vector + keyword)`** (keeps Free-tier search cost at **₹0 / $0**).
3. **Configure System Instructions:**
   ```text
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
Because `AgentOrchestrator` uses `DefaultAzureCredential()`, sign into Azure on your dev machine:
- **Visual Studio:** **Tools $\rightarrow$ Options $\rightarrow$ Azure Service Authentication** (select your Azure account), **or**
- **Terminal:** Run `az login`
- Ensure your account has **Azure AI User / Foundry User** permissions on the Foundry project.

### Step 3: Configure User Secrets
Right-click **`AIManual.Api`** $\rightarrow$ **Manage User Secrets** (keeps secrets outside your Git repository) and paste your **Foundry Project Endpoint**:

```json
{
  "FoundryAgent": {
    "Endpoint": "https://<your-resource>[.services.ai.azure.com/api/projects/proj-ai-learning-v1](https://.services.ai.azure.com/api/projects/proj-ai-learning-v1)",
    "AgentName": "