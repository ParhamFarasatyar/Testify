# 📝 Testify

**Testify** is an online exam web application. Instructors create exams and share a token. Students join with the token, answer the exam questions before the timer ends, see their score, and rate the exam.

The project uses **ASP.NET Web Forms** on **.NET Framework 4.8**, **Entity Framework 6** (Code First), **SQL Server**, and **Autofac** for dependency injection.

---

## 🏗️ Architecture

The solution has four projects. Each project has one clear job. Dependencies point inward, from the outside to the center.

```
Testify/
├── Testify.Domain        🧩 Core entities and enums
├── Testify.Application   ⚙️ Use cases and business rules
├── Testify.Persistence   🗄️ EF6 context, data access, migrations
└── EndPoint.WebForm      🖥️ ASP.NET Web Forms UI
```

### 🧩 Testify.Domain
- Contains the entities: `Person`, `User`, `Exam`, `Question`, `QuestionOption`, `ExamAttempt`, `Answer`, `Log`.
- Contains the enums: `Role`, `SkillLevel`, `Gender`, `ExamState`.
- Contains `IEntity` and `AppException` (a domain exception used for user-facing errors).
- Has no dependency on any other project.

### ⚙️ Testify.Application
- Contains one use case per operation (for example `CreateExam`, `SubmitExamAttempt`, `DeleteExam`, `RateExam`).
- Each use case has an interface (`I...`) and a request/response contract.
- Defines data access interfaces (`IDb`, `IExamDataAccess`, `IUserDataAccess`, `IPasswordHasher`, ...). The outside projects implement them.
- Holds the business rules: validation, scoring, negative points, XP, student level, instructor rating, pagination, and search.
- Helper calculator: `InstructorRatingCalculator` recalculates the instructor rating from rated exams.

### 🗄️ Testify.Persistence
- `DataBaseContext` is the EF6 `DbContext` and implements `IDb`.
- Data access classes implement the Application interfaces with EF6 queries.
- `EntityConfigurations` use the Fluent API to set table rules, lengths, and relations.
- `Migrations` contains Code First migrations. Automatic migrations are disabled.
- `Pbkdf2PasswordHasher` hashes and checks passwords with PBKDF2 (SHA-256, 100,000 iterations, random salt, fixed-time compare).

### 🖥️ EndPoint.WebForm
- ASP.NET Web Forms pages: Home, Login, Register, Admin, Instructors, Students, Add/Edit Exam, Add/Edit User, Attempt Exam, Logs, Error, Access Denied.
- `MainMaster.Master` is the shared layout. It shows a different menu for guests, admins, instructors, and students.
- `BasePage`, `AdminBasePage`, `InstructorBasePage`, and `StudentBasePage` check the login cookie and the user role.
- `App_Start/AutofacConfig.cs` is the composition root. It registers `IDb` and all use cases, data access classes, and services with `InstancePerRequest` lifetime.
- Custom user controls: `StringTextBox`, `RangeTextBox`, `EmailTexttBox`, and `PasswordTextBox`. They wrap a text box and its validators. Validator messages use the shared red `.validation-message` style.
- `AuthCookie` stores the signed-in user in a protected cookie (`MachineKey.Protect`, HttpOnly, 5 hours).
- `Toast` and `SessionToast` show success, error, and info messages.
- Error logging with a fallback: `Error.aspx` saves the exception in the database. If the database save fails, it writes a file to `App_Data/EmergencyLogs`. A background timer (`EmergencyLogRecovery`) moves these files into the database later.
- `Assets/Scripts` and `Assets/Styles` hold the page JavaScript and CSS. Shared colors and styles are in `Theme.css`.

---

## 🧠 Used Principles

- **Layered architecture (Clean/Onion style):** UI depends on Application, Application depends on Domain. Persistence implements Application interfaces. Domain depends on nothing.
- **Dependency Inversion:** use cases depend on interfaces (`IDb`, data access interfaces, `IPasswordHasher`), not on concrete EF classes. Autofac injects the implementations.
- **Separation of Concerns:** pages handle display and input. Use cases handle rules. Persistence handles data.
- **Single Responsibility:** each use case does one job. Each data access class handles one entity group.
- **Use Case / Request-Response pattern:** every operation has an interface and an explicit request and response.
- **Per-request lifetime:** `DataBaseContext` and all use cases are one instance per HTTP request.
- **Query separation:** `IDb.Query<T>()` uses `AsNoTracking()` for reads. `IDb.Set<T>()` tracks entities for writes.
- **Validation at the application layer:** use cases validate input and throw `AppException`. Pages catch it with `TryCatchException` and show a toast.
- **Role-based authorization:** base pages check the role before the page runs.
- **Data snapshot for history:** an `ExamAttempt` keeps `ExamTitle` and `InstructorFullName`, and an `Answer` keeps `QuestionTitle` and `SelectedOption`. So a student can still see an attempt after the exam is deleted.
- **Failure safety:** `SaveChanges` detaches changed entries on failure. Error logs fall back to files when the database is down.

---

## 🛠️ Used Technologies

| Part | Technology |
|---|---|
| Language | C# 12 |
| Platform | .NET Framework 4.8 |
| Web UI | ASP.NET Web Forms (ASPX, code-behind, master page, user controls) |
| ORM | Entity Framework 6.5.2 (Code First, Fluent API, Migrations) |
| Database | Microsoft SQL Server (`Testifydb` connection) |
| Dependency Injection | Autofac 8.0.0 + Autofac.Web 7.0.0 |
| Security | PBKDF2 (Rfc2898DeriveBytes, SHA-256), `MachineKey` protected auth cookie |
| Frontend | Vanilla JavaScript, HTML, CSS |
| Serialization | `JavaScriptSerializer` for exam questions and answers |
| IDE / Build | Visual Studio, MSBuild, JetBrains Rider |

---

## ✨ Project Features

### 👤 Authentication and Access
- 📝 **Register:** create a user with first name, last name, age, gender, role, email, and password.
- 🔑 **Login and Logout:** check email and password with PBKDF2 hash check. Store the signed-in user in a protected cookie. Clear the cookie on logout.
- 🚫 **Access Denied page:** shown when a user opens a page for another role.
- 🧭 **Role-based home page and menu:** guests see guest content. Admins see admin links. Instructors and students go to their own dashboards.
- 🛡️ **Role protection:** admin pages require Admin. exam pages require Instructor. exam attempt pages require Student.

### 🧑‍💼 Admin
- 👥 **User list:** search users by email or name. Use pagination.
- ➕ **Add user:** admin creates a user with any role.
- ✏️ **Edit user:** change person details, role, email, and password.
- 🗑️ **Delete user:** remove a user and the person record. If the admin deletes the own account, the session ends.
- 📋 **Logs page:** view system error logs with pagination. Open a log to see description, exception type, stack trace, and user agent.

### 🧑‍🏫 Instructor
- 👤 **Profile:** show name, email, role, and average rating.
- 📚 **Exam list:** search exams by keywords. Use pagination. Show state, difficulty, time limit, score, and token.
- ➕ **Create exam:** set title, description, state (Published/Closed), difficulty, time limit (1–180 minutes), negative point option, and questions. Each question has a title, content, grade, four options, and one correct option. Total score is the sum of question grades.
- 🔑 **Exam token:** each exam gets a unique token (`exam_<guid>`) to share with students.
- ✏️ **Edit exam:** change details and questions.
- 🗑️ **Delete exam:** delete the exam, its questions, and its options. Student attempts and answers stay, with snapshot fields.

### 🧑‍🎓 Student
- 👤 **Profile:** show name, email, XP, and skill level.
- 🎟️ **Join exam by token:** enter the token to see the exam preview. A closed exam does not open the preview.
- 💪 **Level check:** a student can attempt an exam only if the student level is equal to or higher than the exam difficulty. A missing level counts as Beginner.
- 🚫 **One attempt per exam:** the student cannot start the same exam twice.
- ⏱️ **Attempt exam:** answer one question at a time. A countdown timer uses the exam time limit. If the student refreshes the page, the timer continues from the saved deadline, the current question stays, and the selected answers stay (`sessionStorage`). If time runs out, the exam submits.
- 🧮 **Scoring:** correct answers add the question grade. Wrong answers can reduce the score with negative points when the exam uses them. The score never goes below zero.
- 📊 **Result modal:** show earned score and total score.
- ⭐ **Rate exam:** give 1 to 5 stars after the exam. The exam rating updates, and the instructor rating is the average of the instructor rated exams.
- 🏆 **XP and level:** earned score adds XP. 0–9 XP = Beginner, 10–19 XP = MidLevel, 20+ XP = Advanced.
- 📜 **Attempt history:** view past attempts with pagination. Open an attempt to see each question, the selected answer, and if it was correct.

### 🩺 System
- 🪵 **Exception logging:** unhandled errors go to the `Logs` table with path, IP, method, user, user agent, and stack trace.
- 💾 **Emergency file logging:** if logging to the database fails, the error goes to a file. `EmergencyLogRecovery` retries every 30 minutes and recovers the files into the database.
- 🔔 **Toasts:** success, error, and info messages after actions and redirects.
- ✅ **Validation:** required, range, email regex, password regex, and compare validators. Shared controls always apply the red `.validation-message` style.

---

## 🔄 Project Life Cycle

### 1. Request Life Cycle (one page request)
1. 🌐 The browser sends an HTTP request.
2. 🧱 ASP.NET runs the Autofac modules (`PropertyInjection` and `ContainerDisposal`) from `Web.config`.
3. 🛡️ The page base class (`AdminBasePage`, `InstructorBasePage`, or `StudentBasePage`) reads the auth cookie in `OnInit`. It redirects to Login if there is no user, or to Access Denied if the role does not match.
4. 🎨 `MainMaster` builds the menu for the user role.
5. ⚙️ `Page_Load` uses injected use cases to load data and bind grids, modals, or forms.
6. 🖱️ On a postback, the event handler builds a request and calls the use case.
7. 🧠 The use case validates the request, runs the business rules, calls data access, and saves with `db.SaveChanges()`.
8. 📣 The page sets a toast message and redirects, or opens a modal. If the use case throws `AppException`, `TryCatchException` shows an error toast.
9. ♻️ The request ends and Autofac disposes the request scope.

### 2. User Life Cycle
1. 📝 A user registers or an admin adds the user.
2. 🔑 The user logs in and goes to the dashboard for the role.
3. 🧑‍🏫 An instructor creates an exam and shares the token.
4. 🧑‍🎓 A student joins with the token, checks the preview, and starts the exam.
5. ⏱️ The student answers the questions before the timer ends. The state survives a refresh.
6. ✅ The exam submits on Finish or when time ends. The system saves the attempt and answers, adds XP, updates the student level, and recalculates the instructor rating.
7. ⭐ The student rates the exam.
8. 📜 The student can view the attempt in the history. The instructor can view the average rating. The admin can view system logs.
9. 🚪 The user logs out. The cookie and session clear.

### 3. Development and Database Life Cycle
1. ✏️ Change entities or rules in Domain, Application, Persistence, and Web projects.
2. 🗄️ Add an EF6 Code First migration in `Testify.Persistence/Migrations`. Automatic migrations are off.
3. ▶️ Apply migrations to SQL Server with `Update-Database` in the Visual Studio Package Manager Console (default project: `Testify.Persistence`).
4. 🔌 Register new use cases and data access classes in `App_Start/AutofacConfig.cs`.
5. 🏗️ Build the solution (`Testify.slnx`) and run the Web project with IIS Express.
