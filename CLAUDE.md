# Oracle Gym: project instructions

## What this is and why

This project is a practice gym for the Oracle SQL performance problems interviewers ask about most. For each problem we recreate the issue on this laptop, fix it, prove the difference with numbers, and learn how to explain it in an interview. It is for learning, so understanding matters more than finishing fast.

ఒక్క మాటలో: సమస్యని recreate చేయి, fix చేయి, తేడా చూపించు, interview లో చెప్పడం నేర్చుకో.

## Where things are

| Path | What |
|---|---|
| `README.md` | The one working document: all challenges, their status, interview answers, "Later" notes |
| `posters/` | All posters (PNG) |
| `docs/question-lists.md` | Archive of the original lists and why duplicates were merged. Do not work from it |
| `src/OracleGym/` | ASP.NET Core API (.NET 10). `Program.cs` only wires things up |
| `src/OracleGym/Challenges/<number>-<Name>/` | One folder per challenge: `<Name>Endpoints.cs` (issue, fixed and proof APIs) and the queries class |
| `src/OracleGym/Data/` | `OracleDb.cs` opens the connection. `ProofQueries.cs` is the shared proof query for challenges 3 to 9 |
| `db/` | Oracle setup scripts, named `<number>-<topic name>.sql`. They run only when the database volume is first created |
| `compose.yaml` | Oracle Free and the API in Docker |

## How each challenge is done

1. One API with the issue, one with the fix, same inputs, so they can be compared side by side.
2. Tag each SQL with a comment such as `/* demo_issue */` so it can be found in `v$sqlarea`.
3. Run both on the local Oracle and record the measured result.
4. In `README.md`, in this order: a one-line summary, the concept poster, what happens (one plain sentence, each key term in a line, an everyday comparison, a slow and fast code example) and the fix, the demo with measured numbers, a one-minute interview answer that uses those numbers, and three follow-up questions with answers. Add its row to the results table at the top.
5. A poster in `posters/`: wide, sized for a computer screen, with our own syntax and numbers. File name: `<topic number>-<topic name>-<part>-<what it shows>.png`, for example `02-full-table-scan-1-concept.png`. The list of all questions is `00-all-questions.png`.

A new challenge uses the same number and name everywhere: its folder in `Challenges/`, its `db/` script, its posters and its README section. Register its queries class and its `Map<Name>()` in `Program.cs`, and add its script to `OracleGym.slnx`.

Do the top 10 first, in README order. The list may grow to about 20 or more; new ones go in `README.md`, not in a new file.

## Rules

- Explain in simple Telugu with English technical terms. Interview answers are in simple English with standard technical words.
- In `README.md`, no line is longer than 100 characters, and the break shows in the preview (two spaces at the end of the line). A line may end earlier at a full stop. Write an explanation with several ideas as short points, not a paragraph. Follow-up questions are `**Q:**` and `**A:**`, not a table.
- Never present a result as measured unless it was run here. Mark the rest as not tried yet.
- C# is for learning: plain steps in every challenge (open, command, parameter, reader, `while` loop). No generic helpers, tuples or clever one-liners.
- Keep chat replies short; put the detail in `README.md` and posters.
- Everything for this project stays in this folder.
- If a problem from real work is added, leave out company, client and product names and real data.
- Never delete the Docker volume `oracle-gym_oracle-data` without asking.

## Running it

- Everything in Docker: `docker compose up -d --build`, then http://localhost:5290/api/sql-cache
- F5 in Visual Studio (`OracleGym.slnx`): stop the API container first, because both use port 5290: `docker compose stop api`, then `docker compose up -d oracle`
- SQL*Plus: `docker compose exec oracle sqlplus / as sysdba`
- Database `FREEPDB1`, user `demo`, tables `orders` (1000 rows, challenge 1), `orders_no_index` and `orders_with_index` (500,000 rows each, challenge 2), and the tables of challenges 3 to 10 in the `db/` script with the same number (challenge 6 uses `orders_by_date` from script 03). `db/` scripts do not run again on an existing database: run a new one by hand with SQL*Plus. The password is in `.env`, which is not committed.
- Empty the SQL cache: `docker compose restart oracle`
- Smart App Control on this laptop can block locally built programs. Use Docker then; do not turn it off.
