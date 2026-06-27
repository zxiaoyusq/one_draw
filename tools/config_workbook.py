#!/usr/bin/env python3
"""Create/export the One Stroke Demon gameplay config workbook.

This tool intentionally uses only the Python standard library. Designers edit the
generated .xlsx workbook, then engineers or CI export it to the Unity JSON
runtime payload.
"""

from __future__ import annotations

import argparse
import csv
import json
import re
import sys
import zipfile
from dataclasses import dataclass
from pathlib import Path
from typing import Dict, Iterable, List, Sequence
from xml.etree import ElementTree

NS_MAIN = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
NS_REL = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"
NS_PKG_REL = "http://schemas.openxmlformats.org/package/2006/relationships"


TEMPLATE_SHEETS: Dict[str, Sequence[Sequence[object]]] = {
    "EnemyConfig": [
        ["id", "key", "archetype", "name", "maxHealth", "moveSpeed", "shrineDamage", "openRuneDamageMultiplier", "canBeImmobilizedBySeal", "despawnOnReachShrine", "bodyColor"],
        [1001, "paper_demon", "PaperDemon", "纸傀妖", 20, 4.5, 4, 1.0, True, True, "#F2DBA8"],
        [1002, "swift_wisp", "SwiftWisp", "疾行鬼火", 10, 8.2, 4, 1.0, True, True, "#61F2FF"],
        [1003, "ironclad_demon", "IroncladDemon", "铁甲妖", 55, 2.2, 10, 0.45, True, True, "#9EA3AD"],
        [9001, "ink_nian_boss", "InkNianBoss", "吞墨年兽", 300, 5.5, 12, 1.0, False, False, "#730D14"],
    ],
    "WaveConfig": [
        ["id", "stageId", "waveIndex", "name", "spawnGroup", "clearRequired"],
        [100101, 1001, 1, "左路纸傀", 7001, True],
        [100102, 1001, 2, "双路纸傀", 7002, True],
        [100103, 1001, 3, "火眼疾行", 7003, True],
        [100104, 1001, 4, "风眼铁甲", 7004, True],
        [100105, 1001, 5, "混合压境", 7005, True],
        [100106, 1001, 6, "双门急袭", 7006, True],
    ],
    "SpawnConfig": [
        ["spawnGroup", "enemyId", "count", "interval", "pathIndex"],
        [7001, 1001, 8, 0.08, 0],
        [7002, 1001, 7, 0.08, 0],
        [7002, 1001, 7, 0.08, 1],
        [7003, 1002, 5, 0.06, 0],
        [7003, 1002, 5, 0.06, 1],
        [7003, 1001, 6, 0.08, 0],
        [7004, 1003, 2, 0.12, 0],
        [7004, 1003, 2, 0.12, 1],
        [7004, 1001, 8, 0.08, 1],
        [7005, 1001, 8, 0.06, 0],
        [7005, 1002, 6, 0.05, 1],
        [7005, 1003, 6, 0.10, 0],
        [7006, 1001, 10, 0.05, 0],
        [7006, 1002, 8, 0.05, 1],
        [7006, 1003, 8, 0.08, 1],
    ],
    "BlessingConfig": [
        ["type", "name", "description", "openDamageMultiplier", "returnDamageMultiplier", "smallSealAreaThreshold", "smallSealMarkTickMultiplier", "smallSealEdictDamageMultiplier"],
        ["CinnabarFierce", "朱砂烈", "开放符线基础伤害 +25%", 1.25, "", "", "", ""],
        ["ReturningEdict", "回锋敕", "敕令脉冲到终点后折返一次，返程伤害 50%", "", 0.5, "", "", ""],
        ["SmallSealArt", "小阵真诀", "小封阵叠印更快，敕令伤害更高", "", "", 2.5, 0.6, 1.4],
    ],
    "BattleBalance": [
        ["key", "value"],
        ["configVersion", "2026.06.27.001"],
        ["minClientVersion", "0.1.0"],
        ["stageId", 1001],
        ["stageName", "旧镇妖司"],
        ["blessingAfterWaveNumber", 3],
        ["wavePreviewSeconds", 0.25],
        ["drawingSeconds", 0.15],
        ["resolvedSeconds", 0.2],
        ["cinnabarLength", 14],
        ["shrineMaxHealth", 100],
        ["maxRuneForce", 100],
        ["strokeMaxLength", 14],
        ["strokeMinSampleDistance", 0.1],
        ["strokeSimplifyTolerance", 0.04],
        ["strokeMaxSimplifiedPoints", 64],
        ["maxActivatedElementNodes", 2],
        ["openRuneBaseDamage", 10],
        ["openHitForceGain", 8],
        ["segmentCooldownSeconds", 0.35],
        ["openSlowMultiplier", 0.8],
        ["openSlowSeconds", 0.8],
        ["duplicateTolerance", 0.12],
        ["sealCloseDistance", 0.5],
        ["sealMinimumArea", 1.0],
        ["sealMinimumPointCount", 5],
        ["sealMarkTickSeconds", 1.0],
        ["sealSlowMultiplier", 0.75],
        ["sealImmobilizeMarks", 3],
        ["sealImmobilizeSeconds", 0.5],
        ["fireDamagePerSecond", 3.0],
        ["fireBurnSeconds", 2.0],
        ["windKnockbackDistance", 0.5],
        ["windCooldownSeconds", 1.0],
        ["edictBaseDamage", 15],
        ["edictDamagePerMark", 8],
        ["edictPulseRadius", 0.55],
        ["shrineAttackInterval", 0.7],
        ["shrineAttackDamage", 5],
    ],
    "BossConfig": [
        ["bossId", "phasePreviewSeconds", "phaseOneSwitchSeconds", "phaseTwoDisableIntervalSeconds", "phaseTwoDisableSeconds", "phaseTwoSummonIntervalSeconds", "phaseTwoHealthRatio", "phaseThreeHealthRatio"],
        [9001, 0.6, 2.5, 2.5, 4.0, 4.0, 0.65, 0.3],
    ],
}

CONFIG_SHEET_NAMES = tuple(TEMPLATE_SHEETS.keys())

FIELD_DOC_ROWS: Sequence[Sequence[object]] = [
    ["sheet", "field", "type", "required", "meaning", "rules_or_examples"],
    ["EnemyConfig", "id", "int", True, "敌人唯一 ID，被 SpawnConfig.enemyId 和 BossConfig.bossId 引用。", "稳定不复用；当前 1001/1002/1003/9001。"],
    ["EnemyConfig", "key", "string", True, "面向工具和审阅的稳定英文 key，不参与玩家显示。", "snake_case；同一表内唯一。"],
    ["EnemyConfig", "archetype", "enum", True, "运行时代码中的敌人类型，用于匹配 EnemyArchetype 和 Unity 资产。", "PaperDemon / SwiftWisp / IroncladDemon / InkNianBoss。"],
    ["EnemyConfig", "name", "string", True, "玩家可见敌人名称。", "用于 UI、日志和配置审阅。"],
    ["EnemyConfig", "maxHealth", "int", True, "敌人出生时最大生命值。", "> 0。"],
    ["EnemyConfig", "moveSpeed", "float", True, "敌人沿 WaypointPath 前进速度，单位为世界单位/秒。", "> 0。"],
    ["EnemyConfig", "shrineDamage", "int", True, "敌人抵达神龛时造成的伤害。", ">= 0；Boss 通常不离场但仍保留字段。"],
    ["EnemyConfig", "openRuneDamageMultiplier", "float", True, "受到开放符线基础伤害时的倍率。", ">= 0；铁甲妖当前为 0.45。"],
    ["EnemyConfig", "canBeImmobilizedBySeal", "bool", True, "是否会被封阵叠印后的短定身影响。", "Boss 为 false，普通敌人通常 true。"],
    ["EnemyConfig", "despawnOnReachShrine", "bool", True, "抵达神龛后是否离场回收。", "Boss 为 false，普通敌人为 true。"],
    ["EnemyConfig", "bodyColor", "string", True, "灰盒敌人的显示颜色。", "HTML 色值，如 #F2DBA8 或 #FFFFFFFF。"],
    ["WaveConfig", "id", "int", True, "波次配置行唯一 ID。", "建议 stageId * 100 + waveIndex。"],
    ["WaveConfig", "stageId", "int", True, "所属关卡 ID。", "当前 MVP 只有 1001。"],
    ["WaveConfig", "waveIndex", "int", True, "波次顺序，从 1 开始。", "必须唯一；运行时按场景 wave 数组顺序匹配。"],
    ["WaveConfig", "name", "string", True, "波次玩家可见/调试显示名。", "显示在 HUD 和验证日志中。"],
    ["WaveConfig", "spawnGroup", "int", True, "引用 SpawnConfig 中的一组刷怪序列。", "必须存在于 SpawnConfig.spawnGroup。"],
    ["WaveConfig", "clearRequired", "bool", True, "是否要求本波清场后再进入下一阶段。", "当前 MVP 应保持 true；字段为后续扩展预留。"],
    ["SpawnConfig", "spawnGroup", "int", True, "刷怪组 ID，被 WaveConfig.spawnGroup 引用。", "同组多行按表格顺序依次执行。"],
    ["SpawnConfig", "enemyId", "int", True, "本序列生成的敌人 ID。", "必须存在于 EnemyConfig.id。"],
    ["SpawnConfig", "count", "int", True, "本序列生成敌人数量。", "> 0。"],
    ["SpawnConfig", "interval", "float", True, "同一序列中相邻敌人的生成间隔，单位秒。", ">= 0。"],
    ["SpawnConfig", "pathIndex", "int", True, "使用 Battle_MVP 场景 enemyPaths 的索引。", "0 为左路，1 为右路；越界会被运行时夹取。"],
    ["BlessingConfig", "type", "enum", True, "法诀类型，绑定运行时 BlessingType。", "CinnabarFierce / ReturningEdict / SmallSealArt。"],
    ["BlessingConfig", "name", "string", True, "法诀按钮显示名。", "玩家可见文本。"],
    ["BlessingConfig", "description", "string", True, "法诀说明文本。", "玩家可见文本，需与实际效果一致。"],
    ["BlessingConfig", "openDamageMultiplier", "float", False, "朱砂烈对开放符线基础伤害的倍率。", "仅 CinnabarFierce 使用；空值保留兜底。"],
    ["BlessingConfig", "returnDamageMultiplier", "float", False, "回锋敕返程敕令按首次伤害折算的倍率。", "仅 ReturningEdict 使用；当前 0.5。"],
    ["BlessingConfig", "smallSealAreaThreshold", "float", False, "小阵真诀判定小封阵的面积阈值。", "仅 SmallSealArt 使用；封阵面积小于该值生效。"],
    ["BlessingConfig", "smallSealMarkTickMultiplier", "float", False, "小阵真诀使封阵叠印 tick 间隔缩短的倍率。", "仅 SmallSealArt 使用；0.6 表示更快。"],
    ["BlessingConfig", "smallSealEdictDamageMultiplier", "float", False, "小阵真诀使封阵敕令伤害提高的倍率。", "仅 SmallSealArt 使用；1.4 表示 +40%。"],
    ["BattleBalance", "configVersion", "string", True, "配置版本号。", "建议按日期递增，如 2026.06.27.001。"],
    ["BattleBalance", "minClientVersion", "string", True, "兼容该配置的最低客户端版本。", "MVP 当前为 0.1.0。"],
    ["BattleBalance", "stageId", "int", True, "当前配置对应的关卡 ID。", "当前 MVP 只有 1001。"],
    ["BattleBalance", "stageName", "string", True, "关卡显示名。", "当前为旧镇妖司。"],
    ["BattleBalance", "blessingAfterWaveNumber", "int", True, "第几波结束后弹出法诀三选一。", "当前为 3。"],
    ["BattleBalance", "wavePreviewSeconds", "float", True, "进入每波前的预告时长，单位秒。", ">= 0。"],
    ["BattleBalance", "drawingSeconds", "float", True, "普通波次自动绘制窗口时长，单位秒。", ">= 0；当前测试节奏很短。"],
    ["BattleBalance", "resolvedSeconds", "float", True, "波次清场后的结算等待时长，单位秒。", ">= 0。"],
    ["BattleBalance", "cinnabarLength", "float", True, "HUD 显示的朱砂长度占位值。", "> 0。"],
    ["BattleBalance", "shrineMaxHealth", "int", True, "神龛最大生命值。", "> 0。"],
    ["BattleBalance", "maxRuneForce", "int", True, "符势最大值，达到后可释放敕令。", "> 0。"],
    ["BattleBalance", "strokeMaxLength", "float", True, "单笔绘制最大长度。", "> 0。"],
    ["BattleBalance", "strokeMinSampleDistance", "float", True, "输入采样最小距离，单位世界单位。", "> 0。"],
    ["BattleBalance", "strokeSimplifyTolerance", "float", True, "RDP 简化容差。", ">= 0；越大点越少。"],
    ["BattleBalance", "strokeMaxSimplifiedPoints", "int", True, "简化后最多保留点数。", ">= 2。"],
    ["BattleBalance", "maxActivatedElementNodes", "int", True, "一笔最多激活的阵眼数量。", "当前 MVP 为 2。"],
    ["BattleBalance", "openRuneBaseDamage", "int", True, "开放符线命中的基础伤害。", ">= 0。"],
    ["BattleBalance", "openHitForceGain", "int", True, "开放符线有效命中获得的符势。", ">= 0。"],
    ["BattleBalance", "segmentCooldownSeconds", "float", True, "同敌人同线段再次触发的冷却秒数。", ">= 0。"],
    ["BattleBalance", "openSlowMultiplier", "float", True, "开放符线减速倍率。", "0.8 表示移动速度变为 80%。"],
    ["BattleBalance", "openSlowSeconds", "float", True, "开放符线减速持续秒数。", ">= 0。"],
    ["BattleBalance", "duplicateTolerance", "float", True, "判断重复描线的容差。", ">= 0。"],
    ["BattleBalance", "sealCloseDistance", "float", True, "封阵首尾闭合距离阈值。", "> 0。"],
    ["BattleBalance", "sealMinimumArea", "float", True, "封阵最小有效面积。", "> 0。"],
    ["BattleBalance", "sealMinimumPointCount", "int", True, "封阵最少有效点数。", ">= 3。"],
    ["BattleBalance", "sealMarkTickSeconds", "float", True, "封阵内叠印 tick 间隔秒数。", "> 0。"],
    ["BattleBalance", "sealSlowMultiplier", "float", True, "封阵内敌人减速倍率。", "0.75 表示移动速度变为 75%。"],
    ["BattleBalance", "sealImmobilizeMarks", "int", True, "普通敌人叠到多少印后短定身。", ">= 1。"],
    ["BattleBalance", "sealImmobilizeSeconds", "float", True, "封阵短定身持续秒数。", ">= 0。"],
    ["BattleBalance", "fireDamagePerSecond", "float", True, "火阵眼燃烧每秒伤害。", ">= 0。"],
    ["BattleBalance", "fireBurnSeconds", "float", True, "火阵眼燃烧持续秒数。", ">= 0。"],
    ["BattleBalance", "windKnockbackDistance", "float", True, "风阵眼沿路径反推距离。", ">= 0。"],
    ["BattleBalance", "windCooldownSeconds", "float", True, "同敌人风击退冷却秒数。", ">= 0。"],
    ["BattleBalance", "edictBaseDamage", "int", True, "敕令脉冲基础伤害。", ">= 0。"],
    ["BattleBalance", "edictDamagePerMark", "int", True, "每层镇妖印引爆追加伤害。", ">= 0。"],
    ["BattleBalance", "edictPulseRadius", "float", True, "敕令脉冲命中半径。", "> 0。"],
    ["BattleBalance", "shrineAttackInterval", "float", True, "神龛自动补攻间隔秒数。", "> 0。"],
    ["BattleBalance", "shrineAttackDamage", "int", True, "神龛自动补攻伤害。", ">= 0。"],
    ["BossConfig", "bossId", "int", True, "Boss 使用的敌人 ID。", "必须存在于 EnemyConfig.id，当前为 9001。"],
    ["BossConfig", "phasePreviewSeconds", "float", True, "Boss 换阶段预览/允许重画时长。", ">= 0。"],
    ["BossConfig", "phaseOneSwitchSeconds", "float", True, "P1 左右路径切换间隔秒数。", "> 0。"],
    ["BossConfig", "phaseTwoDisableIntervalSeconds", "float", True, "P2 禁用高触发线段的间隔秒数。", "> 0。"],
    ["BossConfig", "phaseTwoDisableSeconds", "float", True, "P2 单次禁线持续秒数。", "> 0。"],
    ["BossConfig", "phaseTwoSummonIntervalSeconds", "float", True, "P2 召唤纸傀的间隔秒数。", "> 0。"],
    ["BossConfig", "phaseTwoHealthRatio", "float", True, "Boss 血量比例低于等于该值进入 P2。", "0-1；必须高于 phaseThreeHealthRatio。"],
    ["BossConfig", "phaseThreeHealthRatio", "float", True, "Boss 血量比例低于等于该值进入 P3。", "0-1；必须低于 phaseTwoHealthRatio。"],
]

TEMPLATE_SHEETS["FieldDoc"] = FIELD_DOC_ROWS


@dataclass
class WorkbookSheet:
    name: str
    rows: List[List[object]]


def column_name(index: int) -> str:
    name = ""
    while index:
        index, remainder = divmod(index - 1, 26)
        name = chr(65 + remainder) + name
    return name


def escape_xml(value: object) -> str:
    text = "" if value is None else str(value)
    return (
        text.replace("&", "&amp;")
        .replace("<", "&lt;")
        .replace(">", "&gt;")
        .replace('"', "&quot;")
    )


def write_template(path: Path) -> None:
    write_workbook(path, TEMPLATE_SHEETS)


def write_workbook(path: Path, sheets: Dict[str, Sequence[Sequence[object]]]) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(path, "w", compression=zipfile.ZIP_DEFLATED) as archive:
        archive.writestr("[Content_Types].xml", build_content_types(len(sheets)))
        archive.writestr("_rels/.rels", root_relationships())
        archive.writestr("xl/workbook.xml", workbook_xml(sheets.keys()))
        archive.writestr("xl/_rels/workbook.xml.rels", workbook_relationships(len(sheets)))
        archive.writestr("xl/styles.xml", styles_xml())
        for index, (name, rows) in enumerate(sheets.items(), start=1):
            archive.writestr(f"xl/worksheets/sheet{index}.xml", worksheet_xml(rows))


def update_field_doc(path: Path) -> None:
    sheets = {sheet.name: sheet.rows for sheet in read_workbook(path) if sheet.name != "FieldDoc"}
    sheets["FieldDoc"] = [list(row) for row in FIELD_DOC_ROWS]
    write_workbook(path, sheets)


def write_field_doc_csv(path: Path) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8", newline="") as stream:
        writer = csv.writer(stream)
        writer.writerows(FIELD_DOC_ROWS)


def build_content_types(sheet_count: int) -> str:
    sheet_overrides = "\n".join(
        f'<Override PartName="/xl/worksheets/sheet{i}.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>'
        for i in range(1, sheet_count + 1)
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
  <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
  {sheet_overrides}
</Types>"""


def root_relationships() -> str:
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="{NS_PKG_REL}">
  <Relationship Id="rId1" Type="{NS_REL}/officeDocument" Target="xl/workbook.xml"/>
</Relationships>"""


def workbook_relationships(sheet_count: int) -> str:
    rels = [
        f'<Relationship Id="rId{i}" Type="{NS_REL}/worksheet" Target="worksheets/sheet{i}.xml"/>'
        for i in range(1, sheet_count + 1)
    ]
    rels.append(f'<Relationship Id="rId{sheet_count + 1}" Type="{NS_REL}/styles" Target="styles.xml"/>')
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="{NS_PKG_REL}">
  {' '.join(rels)}
</Relationships>"""


def workbook_xml(sheet_names: Iterable[str]) -> str:
    sheets = "\n".join(
        f'<sheet name="{escape_xml(name)}" sheetId="{index}" r:id="rId{index}"/>'
        for index, name in enumerate(sheet_names, start=1)
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<workbook xmlns="{NS_MAIN}" xmlns:r="{NS_REL}">
  <sheets>
    {sheets}
  </sheets>
</workbook>"""


def styles_xml() -> str:
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<styleSheet xmlns="{NS_MAIN}">
  <fonts count="1"><font><sz val="11"/><name val="Calibri"/></font></fonts>
  <fills count="1"><fill><patternFill patternType="none"/></fill></fills>
  <borders count="1"><border/></borders>
  <cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs>
  <cellXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/></cellXfs>
</styleSheet>"""


def worksheet_xml(rows: Sequence[Sequence[object]]) -> str:
    xml_rows = []
    for row_index, row in enumerate(rows, start=1):
        cells = []
        for col_index, value in enumerate(row, start=1):
            ref = f"{column_name(col_index)}{row_index}"
            if isinstance(value, bool):
                cell = f'<c r="{ref}" t="b"><v>{1 if value else 0}</v></c>'
            elif isinstance(value, (int, float)) and not isinstance(value, bool):
                cell = f'<c r="{ref}"><v>{value}</v></c>'
            else:
                cell = f'<c r="{ref}" t="inlineStr"><is><t>{escape_xml(value)}</t></is></c>'
            cells.append(cell)
        xml_rows.append(f'<row r="{row_index}">{"".join(cells)}</row>')
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<worksheet xmlns="{NS_MAIN}">
  <sheetData>
    {''.join(xml_rows)}
  </sheetData>
</worksheet>"""


def read_workbook(path: Path) -> List[WorkbookSheet]:
    with zipfile.ZipFile(path) as archive:
        shared_strings = read_shared_strings(archive)
        sheet_paths = read_sheet_paths(archive)
        return [
            WorkbookSheet(name=name, rows=read_sheet_rows(archive, sheet_path, shared_strings))
            for name, sheet_path in sheet_paths
        ]


def read_shared_strings(archive: zipfile.ZipFile) -> List[str]:
    if "xl/sharedStrings.xml" not in archive.namelist():
        return []
    root = ElementTree.fromstring(archive.read("xl/sharedStrings.xml"))
    strings = []
    for item in root.findall(f"{{{NS_MAIN}}}si"):
        parts = [node.text or "" for node in item.findall(f".//{{{NS_MAIN}}}t")]
        strings.append("".join(parts))
    return strings


def read_sheet_paths(archive: zipfile.ZipFile) -> List[tuple[str, str]]:
    workbook = ElementTree.fromstring(archive.read("xl/workbook.xml"))
    rel_root = ElementTree.fromstring(archive.read("xl/_rels/workbook.xml.rels"))
    rels = {node.attrib["Id"]: node.attrib["Target"] for node in rel_root}
    sheets = []
    for sheet in workbook.findall(f".//{{{NS_MAIN}}}sheet"):
        name = sheet.attrib["name"]
        rel_id = sheet.attrib[f"{{{NS_REL}}}id"]
        target = rels[rel_id].replace("\\", "/")
        if not target.startswith("xl/"):
            target = "xl/" + target
        sheets.append((name, target))
    return sheets


def read_sheet_rows(archive: zipfile.ZipFile, sheet_path: str, shared_strings: Sequence[str]) -> List[List[object]]:
    root = ElementTree.fromstring(archive.read(sheet_path))
    rows = []
    for row in root.findall(f".//{{{NS_MAIN}}}row"):
        values_by_col: Dict[int, object] = {}
        max_col = 0
        for cell in row.findall(f"{{{NS_MAIN}}}c"):
            ref = cell.attrib.get("r", "A1")
            col_index = ref_to_col_index(ref)
            max_col = max(max_col, col_index)
            values_by_col[col_index] = read_cell_value(cell, shared_strings)
        rows.append([values_by_col.get(index, "") for index in range(1, max_col + 1)])
    return rows


def read_cell_value(cell: ElementTree.Element, shared_strings: Sequence[str]) -> object:
    cell_type = cell.attrib.get("t")
    if cell_type == "inlineStr":
        return "".join(node.text or "" for node in cell.findall(f".//{{{NS_MAIN}}}t"))
    value = cell.find(f"{{{NS_MAIN}}}v")
    raw = "" if value is None or value.text is None else value.text
    if cell_type == "s":
        return shared_strings[int(raw)] if raw else ""
    if cell_type == "b":
        return raw == "1"
    return parse_scalar(raw)


def ref_to_col_index(ref: str) -> int:
    letters = re.match(r"[A-Z]+", ref.upper())
    if letters is None:
        return 1
    value = 0
    for char in letters.group(0):
        value = value * 26 + (ord(char) - 64)
    return value


def parse_scalar(value: object) -> object:
    if value is None:
        return ""
    if isinstance(value, bool):
        return value
    text = str(value).strip()
    if text == "":
        return ""
    if text.lower() in {"true", "false"}:
        return text.lower() == "true"
    try:
        if re.fullmatch(r"[-+]?\d+", text):
            return int(text)
        if re.fullmatch(r"[-+]?\d*\.\d+(e[-+]?\d+)?", text, re.IGNORECASE) or re.fullmatch(r"[-+]?\d+e[-+]?\d+", text, re.IGNORECASE):
            return float(text)
    except ValueError:
        return text
    return text


def sheet_to_records(sheet: WorkbookSheet) -> List[Dict[str, object]]:
    rows = [row for row in sheet.rows if any(str(value).strip() for value in row)]
    if not rows:
        return []
    headers = [str(value).strip() for value in rows[0]]
    records = []
    for row in rows[1:]:
        if not any(str(value).strip() for value in row):
            continue
        record = {}
        for index, header in enumerate(headers):
            if not header:
                continue
            value = row[index] if index < len(row) else ""
            record[header] = parse_scalar(value)
        records.append(record)
    return records


def export_json(source: Path, destination: Path) -> None:
    sheets = {sheet.name: sheet_to_records(sheet) for sheet in read_workbook(source)}
    missing = [name for name in CONFIG_SHEET_NAMES if name not in sheets]
    if missing:
        raise SystemExit(f"Missing sheets: {', '.join(missing)}")

    balance = key_value_sheet(sheets["BattleBalance"])
    boss_rows = sheets["BossConfig"]
    database = {
        "configVersion": str(balance.pop("configVersion", "dev")),
        "minClientVersion": str(balance.pop("minClientVersion", "0.1.0")),
        "stage": {
            "id": int(balance.pop("stageId", 1001)),
            "name": str(balance.pop("stageName", "旧镇妖司")),
        },
        "battleBalance": balance,
        "boss": boss_rows[0] if boss_rows else {},
        "enemies": sheets["EnemyConfig"],
        "waves": sheets["WaveConfig"],
        "spawns": sheets["SpawnConfig"],
        "blessings": sheets["BlessingConfig"],
    }
    validate_database(database)
    destination.parent.mkdir(parents=True, exist_ok=True)
    destination.write_text(json.dumps(database, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def key_value_sheet(records: Sequence[Dict[str, object]]) -> Dict[str, object]:
    result: Dict[str, object] = {}
    for row in records:
        key = str(row.get("key", "")).strip()
        if key:
            result[key] = row.get("value", "")
    return result


def validate_database(database: Dict[str, object]) -> None:
    enemies = database["enemies"]
    waves = database["waves"]
    spawns = database["spawns"]
    blessings = database["blessings"]
    errors: List[str] = []
    enemy_ids = collect_unique_ids(enemies, "id", "EnemyConfig", errors)
    wave_ids = collect_unique_ids(waves, "id", "WaveConfig", errors)
    spawn_groups = {int(row["spawnGroup"]) for row in spawns if row.get("spawnGroup") != ""}
    blessing_types = collect_unique_strings(blessings, "type", "BlessingConfig", errors)
    for row in waves:
        if int(row.get("spawnGroup", 0)) not in spawn_groups:
            errors.append(f"WaveConfig {row.get('id')} references missing spawnGroup {row.get('spawnGroup')}")
    for row in spawns:
        if int(row.get("enemyId", 0)) not in enemy_ids:
            errors.append(f"SpawnConfig group {row.get('spawnGroup')} references missing enemyId {row.get('enemyId')}")
        if int(row.get("count", 0)) <= 0:
            errors.append(f"SpawnConfig group {row.get('spawnGroup')} has non-positive count")
        if float(row.get("interval", 0)) < 0:
            errors.append(f"SpawnConfig group {row.get('spawnGroup')} has negative interval")
    if not wave_ids:
        errors.append("WaveConfig must contain at least one wave")
    expected_blessings = {"CinnabarFierce", "ReturningEdict", "SmallSealArt"}
    if not expected_blessings.issubset(blessing_types):
        errors.append("BlessingConfig must contain CinnabarFierce, ReturningEdict, SmallSealArt")
    if errors:
        raise SystemExit("Config validation failed:\n- " + "\n- ".join(errors))


def collect_unique_ids(records: Sequence[Dict[str, object]], key: str, table: str, errors: List[str]) -> set[int]:
    result: set[int] = set()
    for row in records:
        value = row.get(key, "")
        if value == "":
            errors.append(f"{table} contains empty {key}")
            continue
        number = int(value)
        if number in result:
            errors.append(f"{table} contains duplicate {key}: {number}")
        result.add(number)
    return result


def collect_unique_strings(records: Sequence[Dict[str, object]], key: str, table: str, errors: List[str]) -> set[str]:
    result: set[str] = set()
    for row in records:
        value = str(row.get(key, "")).strip()
        if not value:
            errors.append(f"{table} contains empty {key}")
            continue
        if value in result:
            errors.append(f"{table} contains duplicate {key}: {value}")
        result.add(value)
    return result


def main(argv: Sequence[str]) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    subparsers = parser.add_subparsers(dest="command", required=True)
    create = subparsers.add_parser("create-template", help="write the editable xlsx workbook")
    create.add_argument("output", type=Path)
    export = subparsers.add_parser("export-json", help="export xlsx workbook to Unity JSON")
    export.add_argument("source", type=Path)
    export.add_argument("output", type=Path)
    field_doc = subparsers.add_parser("write-field-doc", help="write the field dictionary CSV")
    field_doc.add_argument("output", type=Path)
    upgrade = subparsers.add_parser("update-field-doc", help="add or replace the FieldDoc sheet in an existing workbook")
    upgrade.add_argument("workbook", type=Path)
    args = parser.parse_args(argv)
    if args.command == "create-template":
        write_template(args.output)
    elif args.command == "export-json":
        export_json(args.source, args.output)
    elif args.command == "write-field-doc":
        write_field_doc_csv(args.output)
    elif args.command == "update-field-doc":
        update_field_doc(args.workbook)
    return 0


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
