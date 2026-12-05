# AI 작업 인수인계 — Lilly Transport Speed

## 프로젝트 정보

- 대상 게임: RimWorld 1.7
- 모드 이름: Lilly Transport Speed
- PackageId: `lilly.transport_speed`
- Assembly: `Lilly.TransportSpeed.dll`
- Harmony ID: `lilly.transport_speed`
- 프로젝트: `Source/Mod.csproj`
- 빌드: 모드 루트의 `Build.bat`
- 대상 프레임워크: `net10.0`

## 구현 구조

### 중력 부양선

- 대상 타입: `RimWorld.Planet.Gravship`
- 패치 대상: private property `TraveledPctStepPerTick` getter
- 반환 진행률에 `GravshipMultiplier`를 곱함
- 거리, 연료, 목적지, 착륙 로직은 수정하지 않음

### 셔틀

- 대상 타입: `RimWorld.Planet.TravellingTransporters`
- 패치 대상: private property `TraveledPctStepPerTick` getter
- `TravellingTransporters`의 private `Shuttle` getter로 실제 셔틀 Thing을 가져옴
- 해당 Thing에 `CompShuttle`이 있을 때만 배율 적용
- ThingDef의 `defName`을 키로 셔틀 종류별 배율을 조회
- 개별 설정이 없으면 `DefaultShuttleMultiplier` 사용
- 설정 UI는 활성 모드의 ThingDef 중 `CompProperties_Shuttle`을 포함한 정의를 자동으로 나열
- 일반 수송 포드에는 `CompShuttle`이 없으므로 이 패치로 속도가 바뀌지 않음

## 현재 제한

- 바닐라 및 다른 모드의 셔틀 중 게임의 `CompShuttle` / `CompProperties_Shuttle` 공통 구조를 사용하는 정의를 지원함
- 자체 비행 시스템을 별도로 구현했거나 `CompShuttle`을 사용하지 않는 모드 셔틀은 별도 호환 패치가 필요함
- 한 번의 `TravellingTransporters` 이동 그룹에서는 게임의 private `Shuttle` getter가 반환하는 셔틀을 기준으로 배율을 결정함

## 설정

- 중력 부양선 배율: 0.1x ~ 100.0x
- 기본 셔틀 배율: 0.1x ~ 100.0x
- 셔틀 ThingDef별 배율: 0.1x ~ 100.0x
- 1.0x는 바닐라 속도

## 다음 작업 시 주의

- 사용자의 `RimWorldModBase` README 경로 정책을 유지할 것
- `Assembly-CSharp.dll`은 RimWorld 게임 루트에 있음. `RimWorldWin64_Data/Managed`를 사용하지 말 것
- Harmony는 Workshop의 `2009463077/1.7/Assemblies/0Harmony.dll` 상대경로 참조를 유지할 것
- `Build.bat`은 `GAME_ROOT`와 `HARMONY_PATH`를 스크립트 위치를 기준으로 계산한 뒤 `%%~fI`로 절대경로 정규화해서 MSBuild에 전달할 것. 상대경로 `..\..`를 그대로 `/p:GameRoot`에 전달하지 말 것. `HintPath`는 프로젝트(Source) 디렉터리 기준으로 해석되므로 경로 기준이 달라질 수 있음.
- `Mod.csproj`의 기본 `GameRoot`는 `MSBuildProjectDirectory`(Source 폴더)를 기준으로 게임 루트를 계산하고 `Path.GetFullPath`로 정규화할 것.
- 절대 경로를 Build.bat이나 csproj에 기록하지 말 것
- 코드 수정 후 실제 SDK 10 및 사용자의 RimWorld 1.7 DLL을 사용해 빌드하고, 빌드 성공 여부를 확인할 것
- 속도 패치의 범위를 검토할 때 `CaravanTicksPerMoveUtility`는 건드리지 말 것. 셔틀 비행은 `TravellingTransporters`의 진행률로 제어됨
