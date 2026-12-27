"""
FMCG Dashboard - Synthetic Data Generator
==========================================
Generates the synthetic FMCG dataset for the Power BI dashboard plan.

How to run in VS Code:
1. Install the Python extension and select your Python interpreter.
2. Install dependencies once in the VS Code terminal:
       pip install pandas numpy
3. Open this file and press the Run button (or: python generate_fmcg_data.py)
4. CSV files are written to a "data" folder next to this script.
5. In Power BI Desktop: Home > Get data > Text/CSV, import each CSV,
   and keep table names exactly as the file names.

Data is fully synthetic (fixed seed = same output every run).
No real company, brand, or client data.
"""

from pathlib import Path

OUTPUT_DIR = Path(__file__).resolve().parent / "data"
OUTPUT_DIR.mkdir(parents=True, exist_ok=True)

import numpy as np, pandas as pd
rng = np.random.default_rng(42)

cats = ["Beverages","Dairy","Snacks","Frozen","Home Care","Personal Care"]
cat_price = {"Beverages":420,"Dairy":650,"Snacks":380,"Frozen":720,
             "Home Care":540,"Personal Care":610}   # EGP per case
regions = ["Greater Cairo","Alexandria","Delta","Upper Egypt","Canal & Sinai"]
channels = ["Modern Trade","Traditional Trade","Wholesale","E-commerce"]

# --- DimProduct: 8 SKUs per category, hero SKUs + slow tail ---
prod = []
for ci, c in enumerate(cats):
    for i in range(8):
        price = cat_price[c] * rng.uniform(0.8, 1.35)
        prod.append(dict(SKUKey=ci*8+i+1, SKU=f"SKU-{ci*8+i+1:03d}",
            ProductName=f"{c} Item {i+1}", CategoryKey=ci+1,
            Brand=f"Brand {'ABC'[i % 3]}", PackSize=f"{[6,12,24][i % 3]} pcs",
            UnitCost=round(price*rng.uniform(0.62,0.80),2),
            ListPricePerCase=round(price,2),
            _pop=1.0/(i+1)**0.9))            # popularity, dropped later
DimProduct = pd.DataFrame(prod)
DimCategory = pd.DataFrame({"CategoryKey":range(1,7),"Category":cats})
DimRegion = pd.DataFrame({"RegionKey":range(1,6),"Region":regions})

# --- DimOutlet: 400 outlets, SalesWeight = sales potential ---
n_out = 400
reg = rng.choice(5, n_out, p=[.38,.16,.22,.16,.08])
ch  = rng.choice(4, n_out, p=[.22,.55,.13,.10])
w_base = np.array([9,1.6,7,5])[ch]
DimOutlet = pd.DataFrame(dict(
    OutletKey=range(1,n_out+1), Outlet=[f"Outlet {i+1}" for i in range(n_out)],
    Channel=[channels[i] for i in ch], RegionKey=reg+1, IsUniverse=1,
    SalesWeight=np.round(w_base*rng.lognormal(0,0.45,n_out),2)))

# stocked matrix: outlet x category (distribution gaps built in)
p_stock = np.array([.96,.55,.82,.90])[ch][:,None] * np.ones((1,6))
p_stock[reg==3, 4:] *= 0.65                  # Upper Egypt: home/personal care gap
stocked = rng.random((n_out,6)) < p_stock
stocked[~stocked.any(axis=1), 0] = True      # every outlet stocks something

# --- promo calendar: ~10 promo weeks per category per year ---
dates = pd.date_range("2025-01-01","2026-12-31",freq="D")
promo_weeks = set()
for c in range(6):
    for wk in rng.choice(104, 20, replace=False):
        promo_weeks.add((c, int(wk)))

def season(d, c):
    f = 1.0
    if cats[c]=="Beverages" and d.month in (6,7,8): f = 1.35
    ramadan = (d.year==2025 and d.month==3) or \
              (d.year==2026 and d.month in (2,3))
    if ramadan and cats[c] in ("Dairy","Snacks","Frozen"): f = 1.28
    if d.month==12: f *= 1.10
    return f

out_w = DimOutlet.SalesWeight.values; out_w = out_w/out_w.sum()
# precompute per-category SKU arrays so the loop stays fast
cat_skus = []
for c in range(6):
    s = DimProduct[DimProduct.CategoryKey==c+1]
    cat_skus.append((s.SKUKey.values, s.ListPricePerCase.values,
                     s.UnitCost.values, s._pop.values/s._pop.sum()))
stocked_list = [np.where(stocked[o])[0] for o in range(n_out)]
rows = []
for di, d in enumerate(dates):
    n = rng.poisson(430 * (0.55 if d.dayofweek==4 else 1.0))
    for o in rng.choice(n_out, n, p=out_w):
        c = rng.choice(stocked_list[o])
        keys, prices, costs, pop_p = cat_skus[c]
        i = rng.choice(8, p=pop_p)
        qty = rng.poisson([6,2,25,4][ch[o]]) + 1
        qty = max(1, round(qty * season(d,c) * rng.lognormal(0,0.35)))
        is_promo = (c, di//7) in promo_weeks and rng.random() < 0.85
        if is_promo:
            qty = round(qty * rng.uniform(1.3,1.9))       # uplift
            disc_rate = rng.uniform(0.12,0.25)            # margin dilution
        else:
            disc_rate = rng.uniform(0,0.04) if ch[o]==0 else rng.uniform(0,0.015)
        infl = 1.07 if d.year==2026 else 1.0              # price increase
        gross = qty * prices[i] * infl
        disc  = gross * disc_rate
        ret   = gross * rng.beta(1.2,60) * (1.6 if ch[o]==0 else 1.0)
        rows.append(dict(Date=d.date(), SKUKey=int(keys[i]),
            OutletKey=int(o+1), QtyCases=int(qty), GrossSales=round(gross,2),
            DiscountAmount=round(disc,2), ReturnsValue=round(ret,2),
            NetSales=round(gross-disc-ret,2),
            COGS=round(qty*costs[i]*(1.05 if d.year==2026 else 1),2),
            IsPromo=bool(is_promo), _cat=c+1, _reg=int(reg[o]+1)))
FactSales = pd.DataFrame(rows)          # ~300k rows

# --- FactDistribution: monthly snapshot per outlet x category ---
months = pd.date_range("2025-01-01","2026-12-01",freq="MS")
dist = []
for m in months:
    churn = rng.random((n_out,6)) < 0.02
    now = stocked ^ (churn & stocked)               # occasional delisting
    p_oos = 0.06 + 0.05*(ch[:,None]==1) + 0.04*(reg[:,None]==3)
    oos = (rng.random((n_out,6)) < p_oos) & now
    for o in range(n_out):
        for c in range(6):
            dist.append((m.date(), o+1, c+1, int(now[o,c]), int(oos[o,c])))
FactDistribution = pd.DataFrame(dist, columns=
    ["MonthStart","OutletKey","CategoryKey","IsStocked","IsOutOfStock"])

# --- FactInventory: weekly snapshot, slow tail = high days of cover ---
inv = []
for snap in pd.date_range("2025-01-06","2026-12-28",freq="W-MON"):
    for _, s in DimProduct.iterrows():
        cover = rng.uniform(18,35) if s._pop > 0.35 else rng.uniform(70,170)
        for r in range(5):
            daily = s._pop * [38,16,22,16,8][r]
            expiry = snap + pd.Timedelta(days=int(rng.uniform(25,90))
                        if s.CategoryKey in (2,4) else int(rng.uniform(90,360)))
            inv.append((snap.date(), int(s.SKUKey), r+1,
                        int(daily*cover*rng.lognormal(0,0.25)), expiry.date()))
FactInventory = pd.DataFrame(inv, columns=
    ["SnapshotDate","SKUKey","RegionKey","StockCases","ExpiryDate"])

# --- Targets: monthly region x category (synthetic attainment 90-102%) ---
fs = FactSales.copy(); fs["MonthStart"] = pd.to_datetime(fs.Date).dt.to_period("M").dt.to_timestamp().dt.date
agg = fs.groupby(["MonthStart","_reg","_cat"], as_index=False).agg(
        net=("NetSales","sum"), vol=("QtyCases","sum"))
f = np.where(pd.to_datetime(agg.MonthStart).dt.year==2026,
             rng.uniform(1.00,1.12,len(agg)), rng.uniform(0.96,1.05,len(agg)))
Targets = pd.DataFrame(dict(MonthStart=agg.MonthStart, RegionKey=agg._reg,
    CategoryKey=agg._cat, TargetNetSales=np.round(agg.net*f,2),
    TargetVolumeCases=np.round(agg.vol*f).astype(int)))

for name, df in dict(FactSales=FactSales.drop(columns=["_cat","_reg"]),
        FactDistribution=FactDistribution, FactInventory=FactInventory,
        Targets=Targets, DimProduct=DimProduct.drop(columns=["_pop"]),
        DimCategory=DimCategory, DimOutlet=DimOutlet, DimRegion=DimRegion).items():
    df.to_csv(OUTPUT_DIR / f"{name}.csv", index=False, encoding="utf-8-sig")
    print(f"Saved {name}.csv  ({len(df):,} rows)")
print({k: len(v) for k, v in
       dict(FactSales=FactSales, FactDistribution=FactDistribution,
            FactInventory=FactInventory, Targets=Targets).items()})

print(f"\nDone. CSV files are in: {OUTPUT_DIR}")
