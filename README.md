# Fusion 2 + PlayFab Sandbox

Hands-on learning sandbox for **Photon Fusion 2 (Shared Mode)** and **PlayFab** —
ramping up on the live-service multiplayer stack.

## Progress log

- **Day 1 — Photon Fusion 2 (Shared Mode):** per-client player spawn with state
  authority, networked movement via `NetworkTransform`, using Unity's new Input
  System (keyboard polling). Tested with editor + standalone build in the same
  room: two capsules, each client owns and controls its own.
- **Day 2 — PlayFab:** anonymous login (`LoginWithCustomID`), player data
  read/write (`UpdateUserData` / `GetUserData`), and virtual currency
  grant/spend (`AddUserVirtualCurrency` / `SubtractUserVirtualCurrency`).

## Stack

- Unity 6 (6000.3)
- Photon Fusion 2 — Shared Mode
- PlayFab Client SDK

## Notes

Learning/ramp-up sandbox, not production code. Virtual currency is granted and
spent client-side here for simplicity; in production this would run through the
server (Cloud Script / Server API) to prevent client-side tampering.
