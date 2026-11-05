---
name: photon-fusion2
description: Build or review AquaVex multiplayer with Photon Fusion 2 Host Mode and Photon Voice 2 proximity audio using verified current APIs.
---

# Photon Fusion 2 for AquaVex

Use this skill for implementation, architecture, debugging, or review involving
Photon Fusion 2 networking or Photon Voice 2 in AquaVex. Do not use it for PUN,
Fusion 1, unrelated transport systems, or package installation.

## Version and source discipline

- Current documented baseline: Fusion SDK 2.1.4 stable and Unity Voice SDK
  Realtime5 2.64, as listed by Photon on 2026-10-26.
- Before writing code, verify the versions actually installed in the project and
  consult their matching official documentation or package API. Do not assume
  this baseline is installed.
- Fusion 2.1 requires Realtime 5 and is not compatible with Fusion 2.0 packages.
- Never substitute PUN types such as `PhotonView`, `PhotonNetwork`,
  `PunVoiceClient`, or `PhotonVoiceView` for Fusion APIs.
- Treat any class, member, attribute, package compatibility, or callback not
  confirmed by the installed SDK or official Fusion 2 / Voice 2 docs as
  unverified. State that limitation instead of inventing an API.
- Follow `AGENTS.md` for SOLID, C# style, XML documentation, asset policy, and
  validation; do not duplicate those rules here.

## Host Mode and sessions

- Use one `NetworkRunner` per active gameplay peer. Start the host with
  `NetworkRunner.StartGame(StartGameArgs)` and `GameMode.Host`; clients use the
  corresponding client flow and the same explicit `SessionName` for a private
  room.
- Configure room capacity with `StartGameArgs.PlayerCount`: 2 for 1v1, 4 for
  2v2, and 6 for 3v3. Keep team assignment and readiness in authoritative state.
- For invite-only rooms, use an unpredictable room identifier and
  `IsVisible = false`. `IsOpen` controls whether additional peers may join; close
  it when the match starts or capacity is reached.
- Check the `StartGame` result and its `ShutdownReason`; never treat an awaited
  call as successful without checking `Ok`.
- Use `SessionProperties` only for small matchmaking metadata, not mutable match
  state. Do not expose secrets in room properties.
- Implement only the required `INetworkRunnerCallbacks` behavior. Typical flows
  include `OnPlayerJoined`, `OnPlayerLeft`, `OnInput`, connection failure, and
  shutdown handling. Register callbacks exactly once.
- In `OnPlayerJoined`, only the host/server spawns the player-controlled ship and
  assigns that player's `PlayerRef` as Input Authority. Track the player object
  through Fusion's player-object mapping or one authoritative registry.

## Objects, behaviours, and authority

- Every replicated entity needs a registered prefab or scene object containing
  `NetworkObject`. Put synchronized simulation in focused `NetworkBehaviour`
  components.
- Network state and RPCs are valid only after `Spawned()` has run. Use
  `Despawned(NetworkRunner, bool)` for network teardown and `Render()` only for
  presentation/interpolation work.
- In Host Mode, the host/server is always State Authority. Clients never become
  State Authority for gameplay objects; State Authority cannot be transferred.
- Input Authority identifies the player whose input drives an object. It does
  not authorize writes to canonical network state.
- Use `HasStateAuthority`, `HasInputAuthority`, and `IsProxy` for explicit flow
  control. Validate every client request again on State Authority.
- Separate input collection, authoritative simulation, network state,
  configuration, and presentation. Keep ships, drones, combat, health,
  resources, and destruction in focused components.

## Simulation and state

- Collect a compact struct implementing `INetworkInput` in `OnInput`; consume it
  with `GetInput<T>()` from the controlled object's `FixedUpdateNetwork()`.
- Put tick-based gameplay simulation in `FixedUpdateNetwork()`, not Unity
  `Update()` or `FixedUpdate()`. Fusion can roll back and re-simulate predicted
  ticks in Host Mode.
- Use `[Networked]` auto-properties for persistent replicated state such as
  health, resource counts, alive/destroyed flags, cooldown timers, and match
  phase. Only State Authority commits canonical values.
- Initialize network state in `Spawned()` only from the correct authority.
  Networked properties cannot be accessed before `Spawned()`.
- Use `Runner.DeltaTime`, ticks, and `TickTimer` where appropriate; avoid wall
  clock timers for authoritative gameplay.
- Use `Render()` or interpolation components for visuals that must not mutate
  authoritative gameplay state.

## RPCs

- Use RPCs for transient requests or notifications; use `[Networked]` properties
  for state that late joiners or reconnecting players must observe.
- Fusion RPC method names must contain `RPC` as a prefix or suffix and use only
  supported serializable parameter types.
- In Host Mode, a common request path is
  `[Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]`. The host must
  validate sender authority, ownership, match phase, cooldown, range, resource
  cost, target validity, and replay/duplicate conditions before changing state.
- Use `RpcInfo` when the verified sender identity is needed. Never trust a
  client-provided `PlayerRef`, damage value, hit result, position, or resource
  amount as authoritative.
- RPCs can be discarded around authority changes, spawn timing, disconnects, or
  despawn. Persist consequential outcomes in networked state and avoid relying
  on a final RPC immediately before despawn.

## Spawn, movement, combat, and destruction

- Spawn networked runtime objects only with `Runner.Spawn`; do not use
  `Instantiate` for replicated ships, drones, projectiles, pickups, or debris.
- In Host Mode only the host/server calls `Runner.Spawn` and `Runner.Despawn`.
  Clients request an action; the host validates it and performs the mutation.
- Register network prefabs and rebuild the Fusion object table after prefab
  changes. A spawn position is not automatically synchronized.
- Use `NetworkTransform`, another verified `NetworkTRSP` implementation, or a
  custom network state component for replicated movement. Choose one authority
  path and avoid competing transform writers.
- Simulate ship and drone movement from input on the prediction/state-authority
  path. Keep presentation smoothing outside authoritative state changes.
- Resolve hits, damage, healing, resource spending/gaining, destruction, score,
  and respawn on State Authority. Replicate results through networked state.
- Validate fire rate, ammo/resource cost, line of sight, range, target team,
  current health, match phase, and duplicate hits on the host.
- Despawn only after persistent results such as destroyed state, score, and
  resource rewards are committed. Use networked effects/state for late joiners
  when the visual outcome must persist.

## Photon Voice 2 proximity audio

- Use the Fusion integration types `FusionVoiceClient` and
  `VoiceNetworkObject`; do not use PUN voice integration types.
- Photon Voice needs its own Voice AppId. `FusionVoiceClient` follows the Fusion
  session connection and joins/leaves the corresponding Voice room.
- Add `FusionVoiceClient` beside the `NetworkRunner`. For voice tied to each
  player object, disable `UsePrimaryRecorder` and place `VoiceNetworkObject` on
  the Fusion player prefab.
- Put `Recorder`, `Speaker`, and `AudioSource` in a dedicated child positioned at
  the ship/player voice origin. `VoiceNetworkObject` associates the stream with
  the correct Fusion `NetworkObject.Id`.
- Configure the incoming `AudioSource` with `spatialBlend = 1` and tune its
  `minDistance`, `maxDistance`, and rolloff to the world scale. Treat these as
  configurable balance values. Distance attenuation is local audio playback,
  not an authorization or anti-cheat boundary.
- A microphone stream requires both `Recorder.RecordingEnabled` and
  `Recorder.TransmitEnabled`. Implement local microphone mute by toggling the
  verified `Recorder.TransmitEnabled` property.
- Implement per-player receive mute on the local linked playback path, normally
  by muting or setting volume on that remote `Speaker`'s `AudioSource`; do not
  mutate another player's transmission state.
- Consider Voice Activity Detection and Interest Groups only after measuring.
  Interest Groups can avoid receiving distant/team-irrelevant streams, whereas
  `AudioSource` distance alone only attenuates already received audio.
- Request microphone permission, handle missing or changed devices, and keep
  debug echo disabled outside isolated testing.

## Essential verification

- Confirm installed Fusion and Voice versions, AppIds, Realtime compatibility,
  Fusion weaving for the Voice integration, and registered network prefabs.
- Confirm Host Mode with 2, 4, and 6 peers as separate capacity cases; compilation
  or a single client is not multiplayer validation.
- Test join/leave, host shutdown, failed room join, late join, reconnect policy,
  input loss, spawn/despawn, ownership checks, and room closure.
- Test movement under latency/loss, rollback, damage duplication, invalid client
  requests, simultaneous destruction, and resource conservation.
- Test microphone permission, transmit mute, receive mute, no-device behavior,
  positional attenuation at min/max distance, voice room cleanup, and bandwidth.
- Check Unity compilation, Fusion weaving, and runtime logs. Report separately
  what was not exercised with multiple clients.

## Frequent errors

- Mixing PUN or Fusion 1 examples with Fusion 2.
- Writing networked state from Input Authority or a proxy.
- Using RPCs as persistent state or trusting client-supplied combat results.
- Calling `Instantiate`, changing only a local transform, or despawning from a
  client in Host Mode.
- Accessing networked properties before `Spawned()` or registering callbacks
  multiple times.
- Treating an invisible room as authenticated access; use a strong invite code
  and project authentication requirements.
- Using a Primary Recorder for multiple player objects or leaving
  `UsePrimaryRecorder` enabled for per-player positional voice.
- Forgetting 3D `AudioSource` spatial blend or tuning distances without matching
  scene scale.

## Official references

- https://doc.photonengine.com/fusion/current/
- https://doc.photonengine.com/fusion/v2/getting-started/sdk-download
- https://doc.photonengine.com/fusion/v2/manual/connection-and-matchmaking/matchmaking
- https://doc.photonengine.com/fusion/v2/manual/network-object
- https://doc.photonengine.com/fusion/v2/manual/network-behaviour
- https://doc.photonengine.com/fusion/v2/manual/input/player-input
- https://doc.photonengine.com/fusion/v2/manual/spawning
- https://doc.photonengine.com/fusion/v2/manual/data-transfer/rpcs
- https://doc.photonengine.com/voice/current/
- https://doc.photonengine.com/voice/v2/getting-started/voice-for-fusion
- https://doc.photonengine.com/voice/v2/getting-started/recorder
- https://doc.photonengine.com/voice/v2/reference/optimization
- https://doc.photonengine.com/fusion/v2/video-tutorials/proximity-voice-chat
