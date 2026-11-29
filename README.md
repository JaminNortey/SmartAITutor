**SmartAITutor**

An AI-powered study assistant built with C# and ASP.NET Core Blazor that extracts text from uploaded PDF study materials to generate interactive explanations, summaries, and Q&A support.

**OVERVIEW**

SmartAITutor helps students turn dense lecture notes, textbooks, and academic PDFs into structured, conversational study sessions. Built as a full-stack web application on the .NET ecosystem, it combines Blazor UI components with server-side PDF text extraction and LLM API integration.

**Key Features**
• PDF Document Ingestion: Upload academic PDFs and extract structured text for downstream processing.
• Context-Aware Tutoring: Ask follow-up questions grounded directly in the uploaded document's content.
• Interactive Blazor UI: Responsive, component-driven web interface built with C# and Razor components.
• Session & History Management: Organize study materials and review generated explanations across sessions.

**TECH STACK**

• Frontend & Backend: C#, ASP.NET Core Blazor
• PDF Processing: .NET PDF parsing library (e.g., PdfPig / iText7)
• AI / LLM Integration: LLM REST API integration (Gemini)
• Database / Persistence: Entity Framework Core

**PROJECT STRUCTURE**

SmartAITutor/
├── Components/          # Blazor UI pages and reusable Razor components
├── Services/            # PDF text extraction and AI prompt/API services
├── Models/              # Data models and DTOs
├── wwwroot/             # Static assets and styling
├── appsettings.json     # Application configuration
└── Program.cs           # App startup and dependency injection setup

**GETTING STARTED**

**Prerequisites**
• .NET SDK (8.0 or later)
• An API key for your configured LLM provider

**Installation & Setup**

Clone the repository:
git clone https://github.com/JaminNortey/SmartAITutor.git
cd SmartAITutor

Configure API keys securely using .NET User Secrets or environment variables so secrets are never committed to source control:
dotnet user-secrets init
dotnet user-secrets set "AI:ApiKey" "your-api-key-here"

Restore dependencies and run:
dotnet restore
dotnet run

Open your browser and navigate to the local URL shown in the terminal (typically https://localhost:5001 or http://localhost:5000).

LICENSE

This project is open-source and available under the MIT License.
