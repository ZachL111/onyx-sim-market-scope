# onyx-sim-market-scope

`onyx-sim-market-scope` is a compact C# repository for simulations, centered on this goal: Create a C# reference implementation for market workflows, centered on format conversion, round-trip fixtures, and lossless normalization checks.

## Project Rationale

This is intentionally local and self-contained so it can be inspected without credentials, services, or seeded history.

## Onyx Sim Market Scope Review Notes

Start with `input pressure` and `review cost`. Those cases create the widest score spread in this repo, so they are the best quick check when the model changes.

## Feature Set

- `fixtures/domain_review.csv` adds cases for input pressure and state drift.
- `metadata/domain-review.json` records the same cases in structured form.
- `config/review-profile.json` captures the read order and the two review questions.
- `examples/onyx-sim-market-walkthrough.md` walks through the case spread.
- The C# code includes a review path for `input pressure` and `review cost`.
- `docs/field-notes.md` explains the strongest and weakest cases.

## Architecture

The repository has two validation layers: the original compact policy fixture and the domain review fixture. They are separate so one can change without hiding failures in the other.

The C# code keeps the review rule close to the tests.

## Usage

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/verify.ps1
```

## Test Command

The same command runs the local verification path. The highest-scoring domain case is `stale` at 219, which lands in `ship`. The most cautious case is `edge` at 142, which lands in `ship`.

## Next Improvements

No external service is required. A deeper version would add more negative cases and a clearer boundary around invalid input.
