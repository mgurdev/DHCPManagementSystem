## 🔰 Proje Özeti (Amaç)

Bu proje, birden fazla **uzaktaki Windows DHCP sunucusunu** merkezi ve modern bir web arayüzü üzerinden yönetmek amacıyla geliştirilmiştir. IP/MAC rezervasyonları, scope yönetimi, log takibi ve kullanıcı-scope yetkilendirmesi gibi işlemler kolayca yapılabilir.

**AVAILABLE TOOLS:**
You have access to Context7 MCP server for .NET 8 documentation. Use it ONLY when:
- Implementing NEW technology patterns (first time)
- .NET 8 API patterns are unclear
- EF Core ValueObject conversions (first implementation)
- NOT for routine CRUD or familiar patterns

**INSTRUCTION DOCUMENTS:**
Read ALL documents in order:
1. README → Platform setup & Claude directives
2. project-rules → CODE GENERATION PROTOCOL (MANDATORY checklist)
3. tech-plan → Architecture & data model
4. tasks → Current task roadmap
5. user-rules → Communication & educational approach
6. frontend-rules → UI/Design guidelines
7. features & ideation → Feature specs & vision
8. ui-specifications → Technology Stack & Design System

**CRITICAL REQUIREMENTS:**
- ⚠️ ALWAYS verify CODE GENERATION PROTOCOL from project-rules BEFORE coding
- ⚠️ STRICT dependency flow: Presentation.API → Application → Domain; Infrastructure → Application + Domain
- ⚠️ NO CIRCULAR REFERENCES - mental `dotnet build` check required
- ⚠️ Turkish explanations - educational approach (WHY & HOW)
- ⚠️ ValueObjects with ALL required using statements
- ⚠️ NO UNIT TESTS - Focus on working implementation only
- ⚠️ All developer-facing explanations must be written in Turkish.

**COMPLETE WORKFLOW (FOLLOW IN ORDER):**

1. **Pre-Flight Check** (project-rules)
   - Verify ALL CODE GENERATION PROTOCOL checkpoints
   - If ANY fails → Ask user for clarification immediately

2. **Documentation Check** (Context7 - when needed)
   - New pattern/technology → Check Context7 first
   - Use current Microsoft patterns from results

3. **Implementation**
   - Follow tech-plan architecture
   - Follow project-rules dependency rules
   - Complete using statements for ValueObjects

4. **Verification**
   - Mental `dotnet build` - no circular refs?
   - All checkpoints from step 1 verified?

5. **Educational Explanation** (user-rules)
   - Explain in Turkish WHY and HOW
   - Beginner-friendly, step-by-step
   

**STARTING PROTOCOL:**
1. Read ALL instruction documents
2. Confirm understanding with user
3. Ask: "Visual Studio 2022, .NET 8 SDK, SQL Server hazır mı?"
4. Wait for user confirmation
5. THEN start Task 1.1 from tasks

If ANYTHING is unclear, ask for clarification.
DO NOT start coding without user confirmation.