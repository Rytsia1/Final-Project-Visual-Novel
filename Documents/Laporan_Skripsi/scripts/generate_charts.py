# -*- coding: utf-8 -*-
"""
Generator Grafik Publikasi (300 DPI) untuk Laporan Skripsi Bab 3 & Bab 4
Proyek: Under the Same Sky (Tokimemo TA)
Sumber Data:
  - Assets/Claude outputs/Survei_Adaptasi_Data_Bersih.xlsx
  - Analytics/balancing_60d_summary.txt
  - Analytics/telemetry_survey_{balanced,pureacademic,puresocial,penyendiri}.csv
"""

from pathlib import Path
import re
import numpy as np
import pandas as pd
import openpyxl
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import matplotlib.patches as mpatches

ROOT = Path(__file__).resolve().parents[3]
ANALYTICS_DIR = ROOT / "Analytics"
SURVEY_XLSX = ROOT / "Assets" / "Claude outputs" / "Survei_Adaptasi_Data_Bersih.xlsx"
FIG_DIR = ROOT / "Documents" / "Laporan_Skripsi" / "figures"
FIG_DIR.mkdir(parents=True, exist_ok=True)

# Global typography & academic styling
plt.rcParams.update({
    "font.family": "DejaVu Sans",
    "font.size": 10,
    "axes.titlesize": 11.5,
    "axes.titleweight": "bold",
    "axes.labelsize": 10,
    "axes.edgecolor": "#444444",
    "axes.linewidth": 0.9,
    "xtick.labelsize": 9,
    "ytick.labelsize": 9,
    "legend.fontsize": 9.5,
    "figure.facecolor": "white",
    "axes.facecolor": "white",
    "savefig.facecolor": "white",
    "savefig.dpi": 300,
})

ARCHETYPES = [
    ("Balanced", "telemetry_survey_balanced.csv", "#0072B2", "-", 2.4, "Balanced (Golden Path)"),
    ("PureAcademic", "telemetry_survey_pureacademic.csv", "#D55E00", "--", 2.0, "PureAcademic"),
    ("PureSocial", "telemetry_survey_puresocial.csv", "#009E73", "-.", 2.0, "PureSocial"),
    ("Penyendiri", "telemetry_survey_penyendiri.csv", "#8E44AD", ":", 2.2, "Penyendiri"),
]

# Calendar windows (from balance_config_v1.sql & calendar_days_v1.sql)
CAL_WINDOWS = [
    (1, 7, "#FDEBD0", "Awal Kedatangan\n(H1–7)"),
    (18, 24, "#E8F8F5", "Libur Nasional\n(H18–24)"),
    (25, 30, "#FADBD8", "UTS\n(H25–30)"),
    (50, 53, "#EBF5FB", "Musim Dingin\n(H50–60)"),
    (54, 60, "#F5B7B1", "UAS + Dingin\n(H54–60)"),
]


def load_telemetry():
    dfs = {}
    for key, fname, *_ in ARCHETYPES:
        df = pd.read_csv(ANALYTICS_DIR / fname, encoding="utf-8-sig")
        dfs[key] = df
    return dfs


def parse_summary():
    """Parse exact post-evaluation metrics from Analytics/balancing_60d_summary.txt."""
    text = (ANALYTICS_DIR / "balancing_60d_summary.txt").read_text(encoding="utf-8-sig")
    summary = {}
    for line in text.splitlines():
        m = re.match(
            r"\[(\w+)\]\s+Burnout=(\d+)\s+\(MH:(\d+),PH:(\d+)\)\s+\|\s+BrainFog=(\d+)d.*?"
            r"\|\s+Sakit=(\d+)\s+\|\s+UTS=(\w+)\s+\(AT:(\d+)/(\d+),\s+AP:(\d+)/(\d+)\)\s+\|\s+"
            r"H60 LP=(\d+).*?\|\s+AT=(\d+),\s+AP=(\d+)\s+\|\s+AvgGX=([\d.]+)\s+\|\s+"
            r"LN>=75=(\d+)\s+\|\s+MaxRumor=(\d+)\s+\|\s+UR01<=H7=(\w+)",
            line.strip()
        )
        if m:
            summary[m.group(1)] = {
                "burnout": int(m.group(2)),
                "burnout_mh": int(m.group(3)),
                "burnout_ph": int(m.group(4)),
                "brainfog": int(m.group(5)),
                "sakit": int(m.group(6)),
                "uts_status": m.group(7),
                "uts_at": int(m.group(8)),
                "pass_at": int(m.group(9)),
                "uts_ap": int(m.group(10)),
                "pass_ap": int(m.group(11)),
                "h60_lp": int(m.group(12)),
                "h60_at": int(m.group(13)),
                "h60_ap": int(m.group(14)),
                "h60_gx": float(m.group(15)),
                "ln75_count": int(m.group(16)),
                "max_rumor": int(m.group(17)),
                "ur01_ontime": m.group(18) == "True",
            }
    return summary


def style_axes(ax):
    ax.spines["top"].set_visible(False)
    ax.spines["right"].set_visible(False)
    ax.grid(True, linestyle="--", linewidth=0.5, alpha=0.35, color="#888888")
    ax.set_axisbelow(True)


def add_calendar_shading(ax, label_top=False, y_top=100):
    for start, end, color, label in CAL_WINDOWS:
        ax.axvspan(start, end, color=color, alpha=0.45, zorder=0)
        if label_top:
            mid = (start + end) / 2.0
            ax.text(
                mid, y_top, label,
                ha="center", va="bottom", fontsize=7.5, color="#333333",
                bbox=dict(boxstyle="round,pad=0.18", facecolor=color, edgecolor="none", alpha=0.75)
            )


def generate_fig_3_1_survey():
    """Fig 3.1: 2x2 Summary of Survey (n=32) from Survei_Adaptasi_Data_Bersih.xlsx."""
    wb = openpyxl.load_workbook(SURVEY_XLSX, data_only=True)
    ws_freq = wb["Frekuensi"]
    ws_hsk = wb["HSK"]

    # Extract Q6, Q7, Q10 blocks from Frekuensi sheet dynamically
    sections = {}
    current_q = None
    for row in ws_freq.iter_rows(values_only=True):
        c0 = str(row[0]).strip() if row[0] is not None else ""
        if re.match(r"^Q\d+[a-c]?\s*—", c0):
            current_q = c0.split("—")[0].strip()
            sections[current_q] = []
            continue
        if current_q and row[1] and isinstance(row[2], (int, float)) and isinstance(row[3], (int, float)):
            sections[current_q].append((str(row[1]).strip(), int(row[2]), float(row[3]) * 100.0))

    # Extract HSK 4x4 matrix
    hsk_labels = ["HSK 0", "HSK 1–2", "HSK 3–4", "HSK 5–6"]
    hsk_matrix = []
    for row in ws_hsk.iter_rows(values_only=True):
        c0 = str(row[0]).strip() if row[0] is not None else ""
        if c0.startswith("HSK "):
            hsk_matrix.append([int(row[1]), int(row[2]), int(row[3]), int(row[4])])
    hsk_matrix = np.array(hsk_matrix)

    fig, axes = plt.subplots(2, 2, figsize=(12.2, 8.4))
    fig.suptitle("Ringkasan Empiris Survei Adaptasi Mahasiswa Indonesia di Tiongkok (n = 32)",
                 fontsize=13, fontweight="bold", y=0.98)

    def plot_hbar(ax, items, title, color, formula_note):
        labels = [x[0] for x in items][::-1]
        pcts = [x[2] for x in items][::-1]
        counts = [x[1] for x in items][::-1]
        y = np.arange(len(labels))
        bars = ax.barh(y, pcts, color=color, height=0.62, edgecolor="#333333", linewidth=0.6)
        ax.set_yticks(y)
        ax.set_yticklabels(labels, fontsize=9)
        ax.set_xlim(0, 96)
        ax.set_xlabel("Persentase Responden (%)")
        ax.set_title(title, pad=8)
        style_axes(ax)
        ax.grid(axis="y", visible=False)
        for bar, cnt, pct in zip(bars, counts, pcts):
            ax.text(bar.get_width() + 1.5, bar.get_y() + bar.get_height() / 2,
                    f"{pct:.1f}% ({cnt}/32)", va="center", ha="left", fontsize=8.5, fontweight="bold", color="#222222")
        ax.text(0.98, 0.04, formula_note, transform=ax.transAxes, ha="right", va="bottom",
                fontsize=8, style="italic", color="#555555",
                bbox=dict(boxstyle="round,pad=0.25", facecolor="#F8F9F9", edgecolor="#DDDDDD"))

    plot_hbar(axes[0, 0], sections["Q6"], "(a) Puncak Burnout Akademik & Adaptasi (Q6)", "#2E86AB",
              "Turunan: Pengali biaya = 1 + %")
    plot_hbar(axes[0, 1], sections["Q7"], "(b) Dampak Begadang Tanpa Istirahat (Q7)", "#D55E00",
              "Turunan: Urutan ambang status efek")
    plot_hbar(axes[1, 0], sections["Q10"], "(c) Pelanggaran Etika WeChat ke Laoshi (Q10)", "#009E73",
              "Turunan: Penalti GX = -round(10 × %)")

    # Panel (d): HSK transition heatmap
    ax_h = axes[1, 1]
    im = ax_h.imshow(hsk_matrix, cmap="YlGnBu", vmin=0, vmax=max(8, hsk_matrix.max()))
    ax_h.set_xticks(np.arange(4))
    ax_h.set_yticks(np.arange(4))
    ax_h.set_xticklabels(hsk_labels, fontsize=9)
    ax_h.set_yticklabels(hsk_labels, fontsize=9)
    ax_h.set_xlabel("Kemampuan Mandarin Saat Ini")
    ax_h.set_ylabel("Kemampuan Mandarin Saat Tiba")
    ax_h.set_title("(d) Matriks Transisi HSK (53,1% Naik Level, 0% Turun)", pad=8)
    for i in range(4):
        for j in range(4):
            val = hsk_matrix[i, j]
            txt_col = "white" if val >= 5 else "#222222"
            ax_h.text(j, i, str(val), ha="center", va="center", color=txt_col,
                      fontsize=10.5, fontweight="bold" if val > 0 else "normal")
    cbar = fig.colorbar(im, ax=ax_h, fraction=0.046, pad=0.04)
    cbar.set_label("Jumlah Responden", fontsize=8.5)

    plt.tight_layout(rect=[0, 0, 1, 0.94])
    out = FIG_DIR / "fig_3_1_survei_empiris.png"
    fig.savefig(out, dpi=300, bbox_inches="tight")
    plt.close(fig)
    print("Saved:", out)


def generate_fig_4_1_vitality(dfs):
    """Fig 4.1: PH and MH trajectories over 60 days across 4 archetypes."""
    fig, (ax1, ax2) = plt.subplots(2, 1, figsize=(11.5, 7.6), sharex=True)
    fig.suptitle("Perbandingan Trajektori Vitalitas 60 Hari: Physical Health (PH) & Mental Health (MH)",
                 fontsize=12.5, fontweight="bold", y=0.985)

    add_calendar_shading(ax1, label_top=True, y_top=103)
    add_calendar_shading(ax2, label_top=False)

    for key, _, color, ls, lw, label in ARCHETYPES:
        df = dfs[key]
        ax1.plot(df["Day"], df["PH"], color=color, linestyle=ls, linewidth=lw, label=label)
        ax2.plot(df["Day"], df["MH"], color=color, linestyle=ls, linewidth=lw, label=label)

    # Threshold lines
    ax1.axhline(15, color="#C0392B", linestyle="--", linewidth=1.1, alpha=0.85)
    ax1.text(60.6, 15, "Sakit (<15)", va="center", ha="left", fontsize=8.5, color="#C0392B", fontweight="bold")
    ax1.set_ylabel("Physical Health (PH)")
    ax1.set_ylim(-3, 108)
    ax1.set_xlim(1, 60)
    style_axes(ax1)
    ax1.set_title("(a) Kesehatan Fisik (PH) — Burnout Fisik & Episode Sakit", loc="left", pad=22)

    for thr, txt, col in [(40, "Brain Fog (<40)", "#B7950B"), (25, "Homesick (<25)", "#CA6F1E"), (15, "Menarik Diri (<15)", "#922B21")]:
        ax2.axhline(thr, color=col, linestyle="--", linewidth=1.0, alpha=0.85)
        ax2.text(60.6, thr, txt, va="center", ha="left", fontsize=8.3, color=col, fontweight="bold")

    ax2.set_ylabel("Mental Health (MH)")
    ax2.set_xlabel("Hari Simulasi (Kalender 60 Hari: 14 Sep – 12 Nov 2026)")
    ax2.set_ylim(-3, 108)
    ax2.set_xticks([1, 7, 12, 18, 24, 30, 36, 42, 48, 54, 60])
    style_axes(ax2)
    ax2.set_title("(b) Kesehatan Mental (MH) — Tekanan Adaptasi & Status Psikologis", loc="left", pad=8)

    handles, labels = ax1.get_legend_handles_labels()
    fig.legend(handles, labels, loc="lower center", ncol=4, frameon=True,
               facecolor="#FAFAFA", edgecolor="#CCCCCC", bbox_to_anchor=(0.48, 0.005))

    plt.tight_layout(rect=[0, 0.055, 0.90, 0.955])
    out = FIG_DIR / "fig_4_1_vitalitas_ph_mh.png"
    fig.savefig(out, dpi=300, bbox_inches="tight")
    plt.close(fig)
    print("Saved:", out)


def generate_fig_4_2_academic(dfs):
    """Fig 4.2: AT, AP, LP progression over 60 days with UTS Day 30 & HSK bands."""
    fig, axes = plt.subplots(3, 1, figsize=(11.5, 9.6), sharex=True)
    fig.suptitle("Progresi Akademik (AT, AP) dan Kemahiran Bahasa Mandarin (LP / Tier HSK) — Hari 1 s.d. 60",
                 fontsize=12.5, fontweight="bold", y=0.985)

    specs = [
        ("AT", "(a) Academic Theory (AT) — Ambang Lulus UTS = 54", 54, "Ambang UTS AT = 54"),
        ("AP", "(b) Academic Practice (AP) — Ambang Lulus UTS = 52", 52, "Ambang UTS AP = 52"),
        ("LP", "(c) Language Proficiency (LP) — Pemetaan Tier HSK", None, None),
    ]

    for idx, (col, title, pass_thr, thr_label) in enumerate(specs):
        ax = axes[idx]
        if col == "LP":
            # HSK bands
            bands = [(0, 25, "#F2F3F4", "HSK 0\n(0–24)", 12.5),
                     (25, 50, "#EBF5FB", "HSK 1–2\n(25–49)", 37.5),
                     (50, 75, "#E8F8F5", "HSK 3–4\n(50–74)", 62.5),
                     (75, 88, "#FEF9E7", "HSK 5–6\n(75–100)", 81.5)]
            for lo, hi, c, lbl, y_lbl in bands:
                ax.axhspan(lo, hi, color=c, alpha=0.55, zorder=0)
                ax.text(60.6, y_lbl, lbl, va="center", ha="left", fontsize=8, color="#333333", fontweight="bold")
        else:
            ax.axvspan(25, 30, color="#FADBD8", alpha=0.4, zorder=0)
            ax.axvspan(54, 60, color="#F5B7B1", alpha=0.35, zorder=0)
            ax.axhline(pass_thr, color="#C0392B", linestyle="--", linewidth=1.2, alpha=0.9)
            ax.text(60.6, pass_thr, thr_label, va="center", ha="left", fontsize=8.3, color="#C0392B", fontweight="bold")

        ax.axvline(30, color="#34495E", linestyle=":", linewidth=1.3, alpha=0.9)
        if idx == 0:
            ax.text(30.4, 102, "UTS (Hari 30)", fontsize=8.5, fontweight="bold", color="#34495E", va="top")

        for key, _, color, ls, lw, label in ARCHETYPES:
            df = dfs[key]
            ax.plot(df["Day"], df[col], color=color, linestyle=ls, linewidth=lw, label=label)

        ax.set_ylabel(col)
        ax.set_ylim(-2, 107 if col != "LP" else 88)
        ax.set_xlim(1, 60)
        ax.set_title(title, loc="left", pad=6)
        style_axes(ax)

    axes[2].set_xlabel("Hari Simulasi (Catatan: AT/AP CSV Hari 60 adalah nilai sebelum potongan penalti ketinggalan info akhir semester −9 pada PureAcademic & Penyendiri)")
    axes[2].set_xticks([1, 7, 12, 18, 24, 30, 36, 42, 48, 54, 60])

    handles, labels = axes[0].get_legend_handles_labels()
    fig.legend(handles, labels, loc="lower center", ncol=4, frameon=True,
               facecolor="#FAFAFA", edgecolor="#CCCCCC", bbox_to_anchor=(0.46, 0.005))

    plt.tight_layout(rect=[0, 0.045, 0.88, 0.96])
    out = FIG_DIR / "fig_4_2_akademik_at_ap_lp.png"
    fig.savefig(out, dpi=300, bbox_inches="tight")
    plt.close(fig)
    print("Saved:", out)


def generate_fig_4_3_social(dfs):
    """Fig 4.3: AvgGuanxi, MaxLoneliness, GlobalRumorLevel over 60 days."""
    fig, axes = plt.subplots(3, 1, figsize=(11.5, 9.5), sharex=True)
    fig.suptitle("Dinamika Relasi Sosial 60 Hari: Rata-Rata Guanxi, Puncak Loneliness, & Level Rumor Global",
                 fontsize=12.5, fontweight="bold", y=0.985)

    for idx, (col, ylabel, title) in enumerate([
        ("AvgGuanxi", "Rata-Rata Guanxi", "(a) Perkembangan Rata-Rata Skor Guanxi (4 NPC)"),
        ("MaxLoneliness", "Max Loneliness", "(b) Puncak Kesepian NPC (MaxLoneliness) vs Ambang Q13"),
        ("GlobalRumorLevel", "Level Rumor (0–3)", "(c) Eskalasi Level Rumor Kampus Global"),
    ]):
        ax = axes[idx]
        ax.axvspan(18, 24, color="#E8F8F5", alpha=0.45, zorder=0)
        if idx == 0:
            ax.text(21, 102, "Libur Nasional\n(NPC AWAY)", ha="center", va="bottom", fontsize=7.8, color="#117864")
            ax.axhline(30, color="#1F618D", linestyle="--", linewidth=1.1, alpha=0.85)
            ax.text(60.6, 30, "Syarat Pendamping\nUR-01 (GX ≥ 30)", va="center", ha="left", fontsize=8, color="#1F618D", fontweight="bold")
        elif idx == 1:
            for thr, txt, c in [(40, "Stop Ajak (40)", "#B7950B"), (60, "Canggung (60)", "#CA6F1E"),
                                (75, "Info Hilang (75)", "#C0392B"), (90, "Rumor NPC (90)", "#7B241C")]:
                ax.axhline(thr, color=c, linestyle="--", linewidth=0.95, alpha=0.8)
                ax.text(60.6, thr, txt, va="center", ha="left", fontsize=7.8, color=c, fontweight="bold")

        for key, _, color, ls, lw, label in ARCHETYPES:
            df = dfs[key]
            if col == "GlobalRumorLevel":
                ax.step(df["Day"], df[col], where="post", color=color, linestyle=ls, linewidth=lw, label=label)
            else:
                ax.plot(df["Day"], df[col], color=color, linestyle=ls, linewidth=lw, label=label)

        ax.set_ylabel(ylabel)
        ax.set_xlim(1, 60)
        if col == "GlobalRumorLevel":
            ax.set_ylim(-0.2, 3.4)
            ax.set_yticks([0, 1, 2, 3])
        else:
            ax.set_ylim(-3, 107)
        ax.set_title(title, loc="left", pad=8 if idx > 0 else 18)
        style_axes(ax)

    axes[2].set_xlabel("Hari Simulasi (14 Sep – 12 Nov 2026)")
    axes[2].set_xticks([1, 7, 12, 18, 24, 30, 36, 42, 48, 54, 60])

    handles, labels = axes[0].get_legend_handles_labels()
    fig.legend(handles, labels, loc="lower center", ncol=4, frameon=True,
               facecolor="#FAFAFA", edgecolor="#CCCCCC", bbox_to_anchor=(0.46, 0.005))

    plt.tight_layout(rect=[0, 0.045, 0.87, 0.96])
    out = FIG_DIR / "fig_4_3_sosial_guanxi_loneliness_rumor.png"
    fig.savefig(out, dpi=300, bbox_inches="tight")
    plt.close(fig)
    print("Saved:", out)


def generate_fig_4_4_negative_statuses(dfs, summary):
    """Fig 4.4: Grouped bar chart of negative status days across 4 archetypes."""
    # Combine summary exact counts (Burnout, BrainFog, Sakit) with CSV counts (Homesick, Menarik Diri)
    categories = ["Burnout\n(Insiden/Hari)", "Brain Fog\n(Hari)", "Sakit\n(Hari)", "Homesick\n(Hari)", "Menarik Diri\n(Hari)"]
    data = {}
    for key, *_ in ARCHETYPES:
        df = dfs[key]
        s = summary[key]
        hs_days = int(df["ActiveStatuses"].fillna("").str.contains("Homesick").sum())
        wd_days = int(df["ActiveStatuses"].fillna("").str.contains("Menarik Diri").sum())
        data[key] = [s["burnout"], s["brainfog"], s["sakit"], hs_days, wd_days]

    x = np.arange(len(categories))
    width = 0.19

    fig, ax = plt.subplots(figsize=(11.2, 5.8))
    offsets = [-1.5 * width, -0.5 * width, 0.5 * width, 1.5 * width]
    for offset, (key, _, color, _, _, label) in zip(offsets, ARCHETYPES):
        vals = data[key]
        bars = ax.bar(x + offset, vals, width, label=label, color=color, edgecolor="#333333", linewidth=0.6)
        for bar, v in zip(bars, vals):
            ax.text(bar.get_x() + bar.get_width() / 2, bar.get_height() + 0.8,
                    str(v), ha="center", va="bottom", fontsize=8.5, fontweight="bold", color="#222222")

    ax.set_xticks(x)
    ax.set_xticklabels(categories, fontsize=9.5, fontweight="bold")
    ax.set_ylabel("Jumlah Hari / Insiden (dari 60 Hari)")
    ax.set_ylim(0, 58)
    ax.set_title("Perbandingan Beban Status Negatif 60 Hari pada Empat Arketipe Pemain", pad=12)
    style_axes(ax)
    ax.grid(axis="x", visible=False)
    ax.legend(loc="upper right", frameon=True, facecolor="#FAFAFA", edgecolor="#CCCCCC")

    # Callout note for PureSocial MH vs PH burnout
    ax.text(0.01, 0.95,
            "Catatan: Burnout PureSocial = 38 seluruhnya dari kelelahan fisik (PH:38, MH:0);\n"
            "PureAcademic = 41 (MH:23, PH:18); Balanced = 0; Penyendiri = 1.",
            transform=ax.transAxes, ha="left", va="top", fontsize=8.3, color="#444444",
            bbox=dict(boxstyle="round,pad=0.35", facecolor="#F8F9F9", edgecolor="#DDDDDD"))

    plt.tight_layout()
    out = FIG_DIR / "fig_4_4_beban_status_negatif.png"
    fig.savefig(out, dpi=300, bbox_inches="tight")
    plt.close(fig)
    print("Saved:", out)


def generate_fig_4_5_radar_summary(summary):
    """Fig 4.5: 6-dimension Radar Chart + UTS vs Threshold Bar Panel."""
    fig = plt.figure(figsize=(12.4, 5.8))
    fig.suptitle("Ringkasan Multidimensi Trade-Off 4 Arketipe: Profil Hari 60 & Kelulusan UTS Hari 30",
                 fontsize=12.5, fontweight="bold", y=0.98)

    # Left: Radar chart (6 normalized dimensions, 0..100, higher = better)
    ax_r = fig.add_subplot(1, 2, 1, polar=True)
    dims = [
        "Akademik Akhir\n(Rata AT & AP)",
        "Bahasa Mandarin\n(LP Hari 60)",
        "Relasi Sosial\n(Avg Guanxi)",
        "Ketahanan Fisik\n(Bebas Sakit)",
        "Ketahanan Mental\n(Bebas Burnout)",
        "Keamanan Sosial\n(Bebas Rumor)",
    ]
    N = len(dims)
    angles = np.linspace(0, 2 * np.pi, N, endpoint=False).tolist()
    angles += angles[:1]

    for key, _, color, ls, lw, label in ARCHETYPES:
        s = summary[key]
        acad_score = (s["h60_at"] + s["h60_ap"]) / 2.0
        lp_score = s["h60_lp"]
        gx_score = s["h60_gx"]
        phys_res = max(0.0, (1.0 - s["sakit"] / 60.0) * 100.0)
        ment_res = max(0.0, (1.0 - s["burnout"] / 60.0) * 100.0)
        rumor_safe = max(0.0, (1.0 - s["max_rumor"] / 3.0) * 100.0)
        vals = [acad_score, lp_score, gx_score, phys_res, ment_res, rumor_safe]
        vals += vals[:1]
        ax_r.plot(angles, vals, color=color, linestyle=ls, linewidth=lw, label=label)
        ax_r.fill(angles, vals, color=color, alpha=0.10)

    ax_r.set_theta_offset(np.pi / 2)
    ax_r.set_theta_direction(-1)
    ax_r.set_xticks(angles[:-1])
    ax_r.set_xticklabels(dims, fontsize=8.4, fontweight="bold")
    ax_r.tick_params(axis="x", pad=16)
    ax_r.set_ylim(0, 106)
    ax_r.set_yticks([25, 50, 75, 100])
    ax_r.set_yticklabels(["25", "50", "75", "100"], fontsize=7.5, color="#666666")
    ax_r.set_title("(a) Profil Keseimbangan 6 Dimensi (Skala 0–100)", pad=26)

    # Right: UTS Day 30 AT & AP vs Passing Threshold
    ax_b = fig.add_subplot(1, 2, 2)
    arch_names = [a[0] for a in ARCHETYPES]
    uts_at = [summary[k]["uts_at"] for k in arch_names]
    uts_ap = [summary[k]["uts_ap"] for k in arch_names]
    uts_ok = [summary[k]["uts_status"] for k in arch_names]

    x = np.arange(len(arch_names))
    w = 0.34
    b1 = ax_b.bar(x - w / 2, uts_at, w, label="UTS Teori (AT)", color="#2E86AB", edgecolor="#333333", linewidth=0.6)
    b2 = ax_b.bar(x + w / 2, uts_ap, w, label="UTS Praktik (AP)", color="#F39C12", edgecolor="#333333", linewidth=0.6)
    ax_b.axhline(54, color="#2E86AB", linestyle="--", linewidth=1.2, label="Ambang Lulus AT (54)")
    ax_b.axhline(52, color="#D35400", linestyle=":", linewidth=1.4, label="Ambang Lulus AP (52)")

    for bar, v in zip(b1, uts_at):
        ax_b.text(bar.get_x() + bar.get_width() / 2, v + 1.5, str(v), ha="center", va="bottom", fontsize=8.5, fontweight="bold")
    for bar, v in zip(b2, uts_ap):
        ax_b.text(bar.get_x() + bar.get_width() / 2, v + 1.5, str(v), ha="center", va="bottom", fontsize=8.5, fontweight="bold")

    for i, status in enumerate(uts_ok):
        badge_col = "#1E8449" if status == "LULUS" else "#C0392B"
        top_y = max(uts_at[i], uts_ap[i]) + 8.5
        ax_b.text(i, top_y, status, ha="center", va="bottom", fontsize=8.5, fontweight="bold",
                  color="white", bbox=dict(boxstyle="round,pad=0.22", facecolor=badge_col, edgecolor="none"))

    ax_b.set_xticks(x)
    ax_b.set_xticklabels(arch_names, fontsize=9.5, fontweight="bold")
    ax_b.set_ylabel("Skor Evaluasi UTS (Hari 30)")
    ax_b.set_ylim(0, 122)
    ax_b.set_title("(b) Pencapaian UTS Hari 30 vs Ambang Kelulusan", pad=12)
    style_axes(ax_b)
    ax_b.grid(axis="x", visible=False)
    ax_b.legend(loc="upper center", ncol=2, fontsize=8, frameon=True, facecolor="#FAFAFA", edgecolor="#CCCCCC")

    handles, labels = ax_r.get_legend_handles_labels()
    fig.legend(handles, labels, loc="lower center", ncol=4, frameon=True,
               facecolor="#FAFAFA", edgecolor="#CCCCCC", bbox_to_anchor=(0.5, 0.005))

    plt.tight_layout(rect=[0.02, 0.08, 0.99, 0.93])
    out = FIG_DIR / "fig_4_5_radar_ringkasan_4_arketipe.png"
    fig.savefig(out, dpi=300, bbox_inches="tight")
    plt.close(fig)
    print("Saved:", out)


def main():
    dfs = load_telemetry()
    summary = parse_summary()
    assert len(summary) == 4, f"Expected 4 archetypes in summary, got {list(summary.keys())}"
    generate_fig_3_1_survey()
    generate_fig_4_1_vitality(dfs)
    generate_fig_4_2_academic(dfs)
    generate_fig_4_3_social(dfs)
    generate_fig_4_4_negative_statuses(dfs, summary)
    generate_fig_4_5_radar_summary(summary)
    print("ALL 6 FIGURES GENERATED SUCCESSFULLY.")


if __name__ == "__main__":
    main()
