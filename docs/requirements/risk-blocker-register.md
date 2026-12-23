# Phase 00-R1 Risk and Blocker Register

สถานะ review recommendation ไม่ใช่ user approval ดู [audit](../environment/environment-audit.md).

| ID | Classification / status | Evidence / disposition |
|---|---|---|
| RB-01 | Approval gate — remaining | Phase 01 ยังไม่อนุมัติ ต้อง approve native scope/dependencies/config ตาม proposal |
| RB-02 | Resource risk — open | User snapshot RAM2.13 GiB; independent latest1.26 GiB free/15.73 total; planning4GiBไม่ใช่hard gate; measure sequential native workload |
| RB-03 | Session limitation — characterized | Default tool PS5/systemNode20, broader call PS7/systemNode20; FNM scoped24/npm11ผ่าน; explicit scoped commands required, no global PATH edit |
| RB-04 | Previous Docker access blocker — resolved in broader tool context | daemon26.1.1/linuxamd64/contextdefault,32CPU,image digest verified; sandbox failuresไม่ใช่machine-widefailure |
| RB-05 | Optional capability — deliberately deferred | SQLconnectivity/permissions/reset,runnerisolation,MQTTยังไม่รัน;ไม่blocknativePhase01/02 |
| RB-06 | Runner security/maintenance gate — open before Phase03 | DockerDesktop4.30/Engine26.1.1 เป็น older baseline; review advisories/daemon+kernel/runtime versions และ actual isolation/limits/cleanup ก่อน arbitrary code;ไม่upgradeเอง |
| RB-07 | Dependency compatibility — pending approved implementation | exact Next/React/EF/provider/test pinsยังไม่เลือก/install;registry/build/security validationก่อนใช้ |
| RB-08 | Repository hygiene — pending approval | .gitignore wrapperเดิมผิด;ไม่แก้โดยพลการ;CLAUDE.localยังlocalonlyห้ามstage |
| RB-09 | Portability/rendering — known limits | Mac/AppleSiliconuntested,SQLemulationunsupported,Mermaidunrendered;SVGXMLไม่พิสูจน์render/a11y |
| RB-10 | Data/security controls — designed, unimplemented | SQLitepersistence/recovery/session/path/SQL/runnerต้องผ่านactualphasegates;เอกสารแก้แล้วไม่ใช่controlsverified |

ไม่มี confirmed machine-wide runtime failure ที่บังคับ NO-GO สำหรับ native foundation ตอนนี้ Remaining authorization gate ต้องรอคำตอบผู้ใช้ แม้ recommendation เป็น CONDITIONAL GO.
