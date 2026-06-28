# Space Drone Blood (스페이스 드론 블러드)
> **VR/XR 환경에서 외계 드론의 침공에 맞서 타워를 방어하는 3D 액션 디펜스 게임**

![Main Play Screen](images/main_play.png)

본 프로젝트는 메타버스 아카데미 및 관련 교육 과정을 통해 학습한 **Unity 및 VR/XR 디바이스 연동 기술**을 종합하여 제작한 **1인 개발 디펜스 프로젝트**입니다. 단순한 기능 구현을 넘어, 객체지향 설계(OOP)와 런타임 최적화, 그리고 안정적인 물리 인터랙션을 목표로 개발하였습니다.

---

## 🛠️ 개발 환경 및 기술 스택
- **Engine**: Unity 2022.3+ (3D)
- **Language**: C#
- **Platform**: PC VR (Oculus / Meta Quest 연동)
- **SDK**: Oculus Interaction SDK / ARAVRInput (자체 매핑 라이브러리)
- **Physics & AI**: NavMesh System, Unity Physics Engine

---

## 🌟 핵심 구현 기능

### 1. VR/XR 물리 인터랙션 & 텔레포트 시스템
- **포물선 궤적 텔레포트 (`TeleportCurve.cs`)**
  - VR 컨트롤러의 방향과 발사 강도를 연산하여, 중력 가속도를 적용한 **포물선 물리 궤적 시뮬레이션**을 구현하였습니다.
  - `LineRenderer`를 통해 실시간으로 궤적을 렌더링하고, `Raycast` 충돌 감지를 통해 Terrain 지형 레이어로만 안전하게 텔레포트하도록 오프셋을 보정합니다.
  - 충돌 위치 마커(Circle UI)는 플레이어와 마커 간의 거리에 비례하도록 스케일을 보정하여 원거리 시인성을 향상했습니다.
- **물리 기반 Remote Grab & Throw (`GrabBomb.cs`)**
  - **원격 그랩(Remote Grab)**: 컨트롤러 방향으로 쏘아진 `SphereCast`가 오브젝트를 감지하면, 코루틴 Lerp 보간을 사용해 0.2초간 오브젝트가 손 쪽으로 부드럽게 가속하며 유도되는 자성 연출을 구현했습니다.
  - **근접 그랩(Direct Grab)**: `Physics.OverlapSphere`로 주변 물체를 일괄 감지한 뒤, 루프를 돌며 가장 가까운 거리에 있는 오브젝트를 수학적 연산(`Vector3.Distance`)으로 탐색하여 특정합니다.
  - **자연스러운 투척**: 그랩을 해제하는 순간 리지드바디의 물리 상태(`isKinematic = false`)를 동적으로 복구하고, 컨트롤러의 실시간 이동 속도와 방향 벡터를 물리 엔진에 전달하여 자연스럽게 날아가도록 제어합니다.

<p align="center">
  <img src="images/wave_start.png" width="49%" alt="Wave Start Effect" />
  <img src="images/battle_scene.png" width="49%" alt="Battle Scene UI" />
</p>

- **실드 돔 연출 및 범위 스킬 연동 (`Shield.cs`)**
  - 스킬 게이지 충전 시 발동 가능한 실드 돔 배리어 기믹을 구현했습니다. 육각형 패턴의 이펙트 셰이더와 연동하여 기지 영역을 감싸는 동적 방어 연출을 처리합니다.

<p align="center">
  <img src="images/shield_skill.png" width="60%" alt="Shield Skill Effect" />
</p>

### 2. 객체지향 설계(OOP) 기반 터렛 아키텍처
- **상속을 통한 확장성 설계 (`Turret.cs` ➡️ `TurretAOE.cs`)**
  - 사격 트리거, 감지 범위 체크, `LineRenderer`를 활용한 빔 사격 연출 등 터렛의 기본 로직은 베이스 클래스(`Turret`)에 정의하여 코드의 중복을 제거하였습니다.
  - 이를 상속받은 광역 공격 터렛(`TurretAOE`)은 부모 클래스의 메서드들을 기반으로 `Physics.OverlapSphere`를 연계한 다중 충돌 범위 데미지 로직을 추가하여 확장했습니다.
- **삼각함수 기반 사거리 가시화**
  - 삼각함수($Sin, Cos$) 공식을 활용해 터렛 주변의 원형 좌표들을 실시간 연산하여, `LineRenderer`로 사거리 경계선을 3D 월드 상에 명확하게 그렸습니다.

### 3. FSM 기반 몬스터 AI 상태 관리 (`DroneAI.cs`)
- 유한 상태 머신(Finite State Machine, FSM) 구조를 적용하여 적 드론이 **Idle ➡️ Move ➡️ Attack ➡️ Damage ➡️ Die** 상태 간에 유기적이고 엄격한 규칙에 따라 상태 전이가 일어나도록 구현했습니다.
- 피격 상태(`Damage`) 전이 시, 일시적으로 에이전트 주행을 멈추고 렌더러의 Material 색상을 붉은색으로 피드백 코루틴 연출을 적용해 타격감을 보완했습니다.

### 4. 게임오버 상태 관리 및 씬 제어 UI (`EndingUI.cs`)
- 타워의 체력(HP)이 0 이하로 떨어지는 게임 오버 조건 검출 시, `EndingUI` 팝업 시퀀스를 비동기 호출합니다.
- UGUI 버튼 이벤트 매핑을 통해 씬 재로드(Retry) 및 로비 이동(Quit) 기능의 분기 처리를 유기적으로 조율합니다.

<p align="center">
  <img src="images/ending_ui.png" width="40%" alt="Ending UI Screen" />
</p>

#### 📊 시스템 플로우 다이어그램
![System Flowchart](images/system_flowchart.png)

#### 💻 FSM 주요 구현 코드
<p align="center">
  <img src="images/code_fsm_variables.png" width="49%" alt="FSM State Variables" />
  <img src="images/code_fsm_switch.png" width="49%" alt="FSM Switch Logic" />
</p>

---

## 🛠️ 트러블슈팅 및 성능 최적화 (Troubleshooting)

### ① 실시간 몬스터 소멸 시 NullReferenceException 방지 (`Turret.cs`)
- **문제 상황**: 디펜스 게임의 특성상 사거리 콜라이더 안에 여러 몬스터가 들어와 있는 상태에서, 다른 터렛이나 타워에 의해 실시간으로 몬스터가 파괴(`Destroy`)되면 터렛 조준 대상 리스트(`dronesInRange`)에 Null 참조가 발생하며 에러가 빈발했습니다.
- **해결 방식**:
  - 가장 가까운 적을 탐색할 때 리스트를 순방향이 아닌 **역순 루프(`for (int i = dronesInRange.Count - 1; i >= 0; i--)`)**로 순회하도록 구현했습니다.
  - 탐색 도중 Null이 감지되거나 비활성화된 오브젝트는 즉시 리스트에서 안전하게 제거(`RemoveAt`)하여, 프레임 도중 소멸한 적에 대한 예외 처리를 완벽하게 격리하고 에러 발생율을 0%로 만들었습니다.

### ② 고지대 경로 탐색 불안정 현상 해결 (`DroneAI.cs`)
- **문제 상황**: 지형에 고저차가 있는 특정 구역에서 적 드론(`NavMeshAgent`)이 타겟(타워)을 추적할 때, Y축(높이) 데이터 편차로 인해 가끔 에이전트의 경로 탐색이 끊기거나 제자리에서 맴도는 현상이 발견되었습니다.
- **해결 방식**:
  - 3D 공간 상에서 타겟의 실제 위치 좌표를 복사하되, 에이전트의 주행 고도에 해당하는 가상 벡터(Y값을 1f로 고정 보정)를 생성하여 `SetDestination`에 전달함으로써 주행 경로 탐색의 안정성을 100% 확보했습니다.

#### 💻 NavMesh Y축 보정 구현 코드
![NavMesh Y-Axis Compensation](images/code_drone_move.png)

### ③ ScriptableObject를 사용한 메모리 최적화 (`DroneAI.cs`)
- **문제 상황**: 씬에 수십 마리의 드론이 스폰될 때, 각 드론 스크립트마다 이름, 최대 체력, 공격 속도 등 정적 속성 데이터를 개별적으로 들고 있어 불필요한 메모리 낭비와 런타임 성능 파편화 우려가 있었습니다.
- **해결 방식**:
  - 플라이웨이트(Flyweight) 디자인 패턴을 모티브로 하여, 드론의 정적 스탯 데이터를 `ScriptableObject` 에셋인 `DroneData`로 분리하였습니다.
  - 수백 마리의 드론 인스턴스가 동일한 SO 파일의 참조만을 공유하게 설계하여, 개별 메모리 할당을 줄이고 스폰 성능 최적화를 이루었습니다.

---

## 📂 핵심 스크립트 구조
- `DroneAI.cs`: ScriptableObject 기반 데이터 연동 및 FSM/NavMesh 기반 몬스터 AI 제어 스크립트
- `Turret.cs`: UGUI LineRenderer 연출 및 Raycast 기반 단일 사격 터렛의 베이스 스크립트
- `TurretAOE.cs`: `Turret`을 상속받아 광역 물리 검출 및 삼각함수 사거리 표식을 추가한 특수 터렛 스크립트
- `GrabBomb.cs`: VR 컨트롤러 입력을 통한 물리 그랩(Direct/Remote) 및 투척 기믹 제어 스크립트
- `TeleportCurve.cs`: VR 컨트롤러 빔 조작 및 실시간 포물선 궤적 연산 기반 이동 스크립트
- `SkillUIManagement.cs`: 적 처치 시그널 수신 및 Observer 패턴을 활용한 사용자 스킬 UI 제어 매니저
