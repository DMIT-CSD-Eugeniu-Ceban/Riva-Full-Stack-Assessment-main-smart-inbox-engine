
## AI Usage Disclosure

Please answer the following questions about your use of AI tools during this assessment:

1. **Did you use any AI tools (ChatGPT, GitHub Copilot, Cursor, etc.) during this assessment?**
Yes

2. **If yes, which AI tools did you use?**
ChatGPT

3. **How did you use AI tools? **
AI was used as a support tool for clarification.  
   All code was reviewed, adapted, and validated by me.

4. **What percentage of your code was AI-generated vs. written by you?**
Approximately 15–20% AI-assisted, 85–90% authored and integrated by me.

5. **Did you use AI to help with the test implementation?**
for guidance

6. **Any additional comments about your AI usage?**
N/A
---

For setup instructions, see SETUP.md
For assignment details, see ASSIGNMENT.md


# Smart Inbox Engine (Inbox Zero Engine)

A simple “Smart Inbox” engine that accepts a list of raw emails, calculates a `priorityScore` (0–100) for each email, sorts them by priority (highest first), and returns the enriched results. A vanilla JavaScript frontend calls the API and renders the sorted output with visual priority cues.

---

## Project Structure

```
.
├── server/          # .NET Web API backend
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   └── Program.cs
├── client/          # JavaScript frontend
│   └── index.html
└── README.md
```


---

## Prerequisites

- .NET 9 SDK
- A modern browser
- VS Code Live Server extension (recommended) or any static file server

---

## How to Run

### 1) Start the Backend API

From the root folder (`submission/`):

```bash
cd server
dotnet restore
dotnet run

API will be available at:

http://localhost:5000

Swagger UI: http://localhost:5000/swagger

Note: If you need to run unit tests, stop the running API first (Ctrl+C) to avoid file-lock issues on Windows.

2) Start the Frontend
Option A (Recommended): VS Code Live Server

Open submission/ in VS Code

Right-click client/index.html

Select Open with Live Server

The page opens at a URL similar to http://127.0.0.1:5500/client/index.html

Option B: Simple HTTP server (example)

If you have Python installed:

cd client
python -m http.server 3000

Open:

http://localhost:3000

API Contract
POST /api/inbox/sort

Request Body: JSON array of email objects:

[
  {
    "sender": "boss@company.com",
    "subject": "URGENT: Production DB Down",
    "body": "Please fix this immediately.",
    "receivedAt": "2026-01-06T06:00:00Z",
    "isVIP": true
  }
]


Response Body: same list, with priorityScore, sorted by score (descending):

[
  {
    "sender": "boss@company.com",
    "subject": "URGENT: Production DB Down",
    "body": "Please fix this immediately.",
    "receivedAt": "2026-01-06T06:00:00Z",
    "isVIP": true,
    "priorityScore": 82
  }
]

Priority Scoring Rules

VIP Status: +50 if isVIP is true

Urgency Keywords: +30 if subject contains Urgent, ASAP, or Error (case-insensitive)

Time Decay: +1 point per hour since receivedAt (older emails become more urgent)

Spam Filter: -20 if body contains Unsubscribe or Newsletter (case-insensitive)

Clamp: final score is clamped to [0..100]


Frontend Behavior

Click Load & Sort Emails to send mock data to the backend.

The UI displays: Subject, Sender, Priority Score.

Visual cues:

High Priority (priorityScore > 70) → Red

Low Priority (priorityScore < 30) → Green

Medium (30..70) → Neutral

Running Unit Tests

From the root folder (Riva-Full-Stack-Assessment-main/):

cd server/Tests
dotnet test

cd server/Tests
dotnet test

Windows note: If dotnet run is currently running, stop it first (Ctrl+C) before running tests to avoid executable file-lock errors.


CORS

CORS is configured in server/Program.cs to allow common frontend origins, including:

http://127.0.0.1:5500 (Live Server)

http://localhost:5500

http://localhost:3000

If your frontend runs on a different port, add that origin to the CORS policy in Program.cs.







