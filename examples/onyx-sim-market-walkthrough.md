# Onyx Sim Market Scope Walkthrough

This note is the quickest way to read the extra review model in `onyx-sim-market-scope`.

| Case | Focus | Score | Lane |
| --- | --- | ---: | --- |
| baseline | input pressure | 188 | ship |
| stress | state drift | 214 | ship |
| edge | review cost | 142 | ship |
| recovery | decision risk | 201 | ship |
| stale | input pressure | 219 | ship |

Start with `stale` and `edge`. They create the widest contrast in this repository's fixture set, which makes them better review anchors than the middle cases.

The next useful expansion would be a malformed fixture around state drift and decision risk.
