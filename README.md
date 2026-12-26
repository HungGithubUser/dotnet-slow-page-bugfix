# .NET bug fix example: a page that gets slower every month

**The page took 2.6 seconds and now takes 0.4. With five people opening it at once: 9.7 seconds before, 1.2 after.
One line changed, and the page shows exactly the same numbers.**

This is my own example, made with AI tools. It is not client work: the company, the message and the data are invented.
The code, the bug and the measurements are real, and you can run them yourself.

ASP.NET Core and EF Core 10 (.NET 10, long-term support), PostgreSQL 18.

## What you would get for a job like this

| | Here |
|---|---|
| Your problem, in your words | [COMPLAINT.md](COMPLAINT.md) |
| A test that fails because of the bug | [commit ab7ee5c](../../commit/ab7ee5c) |
| The smallest fix, as its own change | [commit f976374](../../commit/f976374) |
| All tests, before and after | [below](#tests) |
| One page to keep: cause, fix, what was not checked, how to undo | [NOTE-FOR-CLIENT.md](NOTE-FOR-CLIENT.md) |

## The bug

The page "Unpaid invoices" loaded every invoice and every payment ever made, then threw the paid ones away.
With test data nobody notices. With each month of real invoices it gets slower.

```diff
 var customers = await db.Customers
-    .Include(c => c.Invoices)
+    .Include(c => c.Invoices.Where(i => i.Total > i.Payments.Sum(p => p.Amount)))
     .ThenInclude(i => i.Payments)
     .ToListAsync();
```

## Before and after

1,200 invented customers, one invoice every two weeks, 8 years: 249,600 invoices.

| Opening the page | Before | After |
|---|---:|---:|
| One person | 2.6 s | 0.4 s |
| Five people at the same moment | 9.7 s | 1.2 s |
| Rows read from the database | 285,188 | 1,249 |
| Memory the app asked for | 879 MB | 4 MB |
| What the page shows | | exactly the same |

Times are the middle value (median) of the first of two runs on one computer (app and database: 2 processor cores each).
The second run gave 2.6 and 0.3 seconds, and 9.2 and 1.1. Your times will differ; the rows will not.

## Other ways to fix it

Measured with the same invoices, one run each on the same computer. The page showed the same each time.

| | One person | Five people | Rows read |
|---|---:|---:|---:|
| This fix | 0.36 s | 1.3 s | 1,249 |
| This fix with `AsNoTracking()` | 0.49 s | 1.3 s | 1,249 |
| Load only customers who owe something | 0.84 s | 2.5 s | 489 |
| Select only the columns the page shows | 0.44 s | 1.4 s | 489 |

None was clearly faster, so the smallest change won. It still loads all 1,200 customers. The last one reads less, but it rewrites the page's code.

## Tests

| | Passed | Failed |
|---|---:|---:|
| As the client had it | 9 | 0 |
| With the new test, before the fix | 9 | 1 |
| After the fix | 10 | 0 |

The new test counts rows, not seconds, so it gives the same answer on a fast and on a slow computer. It failed with:

```
10 customers with 1 open invoice each. The page read 20 rows when each had 1 paid invoice,
and 1010 rows when each had 100.
```

## Run it

You need Docker and git.

```
git clone https://github.com/HungGithubUser/dotnet-slow-page-bugfix.git
cd dotnet-slow-page-bugfix
docker compose run --rm --build test
docker compose run --rm --build measure
```

To see it fail, go back to the commit before the fix, and run the same two commands:

```
git checkout ab7ee5c
```

`git checkout main` brings you back. Clean up with `docker compose down --rmi local`.

## Author

Duong Quang Hung. I fix one bug at a time this way: [how it works](https://hunggithubuser.github.io/reliable-backend/bugfix.html).
