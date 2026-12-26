# Note: the slow "Unpaid invoices" page

*Own example, made with AI tools, not client work. A real job ends with a note like this one.*

**Result.** With 8 years of invoices the page now opens in 0.4 seconds instead of 2.6 on the test computer.
With five people at once: 1.2 seconds instead of 9.7. The numbers on the page are the same.

**Cause.** To show the few unpaid invoices, the page first loaded all invoices and payments since the start.
Every month added more, so the page got slower even without new customers.

**Fix.** One line, in `src/Brightpane/Pages/Unpaid.cshtml.cs`. The database now leaves out the paid invoices.
Nothing in your data changes, and there is no database update to run.

**How it was checked**
- A new test fails without the fix and passes with it. It stays in your project and fails if this bug comes back.
- Your 9 other tests pass before and after.
- With 249,600 invented invoices, some paid in parts, too much or never, the page shows exactly the same before and after.

**Not checked**
- Your own server and your real data. Please open the page after the update and compare the total with the old one.
- More than five people at once, and other pages.
- The page still gets a little slower with the years, because the database adds up all payments each time: 0.04 seconds
  with 1 year of invoices, 0.4 with 8. That is fine for now. If it ever is not, the next step is to store "paid" on the invoice.

**Seen, not changed**
- An invoice with a minus amount (a credit note) is not on the page, so it does not lower what a customer owes.
- A payment can be higher than what is still open, and saving the same payment twice counts it twice. There is no warning.

**How to undo.** Run `git revert f976374` (this takes back only this one change) and put the site online again the way you normally do. There is nothing to restore in the database.
