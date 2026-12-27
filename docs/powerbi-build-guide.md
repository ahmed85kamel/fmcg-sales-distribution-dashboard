# خطة بناء FMCG Dashboard في Power BI بـ DAX

دليل عملي تبني بيه بنفسك في Power BI Desktop نفس الداشبورد التنفيذية العربية: صفحة واحدة بتجاوب على 8 أسئلة بيزنس، بفلاتر فترة ومنطقة وقناة وفئة، وتصميم حديث teal/amber.

> [!WARNING]
> البيانات هنا **synthetic بالكامل** مولّدة بسكريبت، من غير أي بيانات شركة حقيقية ولا أسماء براندات حقيقية. ده مشروع بورتفوليو وcase study للتعلم والتحضير للمقابلات، ومش خبرة FMCG عملية — قدّمه دايمًا بالوصف ده.

## 1. النتيجة المستهدفة وخريطة الصفحات

الصفحة الرئيسية **Executive** بتجاوب بالترتيب على:

1. هل بنحقق التارجت؟ (مبيعات، حجم، هامش، توزيع مقابل الهدف والسنة اللي فاتت)
2. النمو جاي منين؟ (سعر / حجم / مزيج منتجات)
3. أي فئات وأصناف بتكسب، وأيها عبء على الهامش؟
4. التوزيع بيغطي السوق؟ وفين نفاد الرف؟
5. البروموشن بيكسب فعلًا ولا بيحرق هامش؟
6. المخزون سليم؟ (أيام تغطية، بطيء الحركة، قرب انتهاء، مرتجعات)
7. أي منطقة × قناة محتاجة تدخل؟
8. إيه القرارات المطلوبة النهارده؟

صفحات اختيارية بعد ما الرئيسية تخلص: **SKU drillthrough** (صنف واحد: مبيعاته وهامشه وتوزيعه ومخزونه)، **Region drillthrough**، **Promotion drillthrough**، وصفحة **Tooltip** صغيرة لشرح KPI. ابدأ بالرئيسية بس؛ الباقي تحسينات.

### التخطيط على الكانفس

- حجم الصفحة: 1600×900 (Custom من Page settings) عشان تستوعب 8 أقسام من غير زحمة، أو 1280×720 لو هتعرض على شاشة عادية وتقسم الأقسام 5–8 في صفحة تانية.
- هامش خارجي 16px ومسافة بين الكروت 12px. كل قسم داخل مستطيل (Shape) أبيض بحواف دائرية 12px وظل خفيف، وعنوانه سؤال البيزنس نفسه مش اسم الـ chart.
- القراءة RTL: أول KPI فوق على اليمين، والفلاتر في شريط علوي، والقرارات في آخر الصفحة بعرض كامل. Power BI بيرسم من الشمال، فانت اللي بترتب العناصر يمين-لشمال يدويًا.
- كروت KPI: 5 كروت بعرض متساوي في الصف العلوي (Net Sales، Attainment %، Volume Cases، Margin %، Weighted Distribution %). كل كارت: الرقم كبير، وتحته delta مقابل LY ومقابل التارجت، وsparkline صغير.
- ترتيب الأقسام تحت الكروت: صف (النمو waterfall + الفئات)، صف (التوزيع + البروموشن)، صف (المخزون + منطقة×قناة)، وبعدين شريط القرارات.

### الألوان والخطوط

| العنصر | Light | Dark |
|---|---|---|
| Primary teal | `#0E7C66` | `#2FBF9B` |
| Deep teal (عناوين) | `#0B3B34` | `#E6F4F0` |
| Accent amber | `#D97706` | `#F5B04C` |
| خلفية الصفحة | `#F4F7F6` | `#0E1B18` |
| خلفية الكارت | `#FFFFFF` | `#16261F` |
| نص أساسي | `#1A2B27` | `#EAF2EF` |
| نص ثانوي | `#5C726B` | `#9DB8B0` |
| سلبي (burnt orange) | `#C2410C` | `#F08A4B` |

السلبي برتقالي محروق مش أحمر صريح، والإيجابي teal مش أخضر فاقع: أوضح لعمى الألوان، ودايمًا معاه سهم ▲▼ أو نص، مش لون لوحده.

الخط: Segoe UI للنصوص والأرقام (آمن في Power BI Service وبيعرض عربي كويس)، والعناوين Segoe UI Semibold. لو عندك خط Cairo مثبّت محليًا ممكن تستخدمه للعناوين، بس اعرف إنه هيقع لـ Segoe UI عند أي حد يفتح الملف من غير الخط.

قواعد تنسيق شرطي ثابتة في كل الصفحة: attainment ≥ 100% teal، من 95% لـ 100% amber، أقل من 95% برتقالي محروق. نفس المنطق للـ deltas، وهنعملها بـ measures بترجع لون (قسم 4.8) بدل ما تظبطها يدويًا في كل visual.

## 2. توليد البيانات التجريبية

### الجداول وحبيباتها (grain)

| الجدول | الحبيبة | أهم الأعمدة |
|---|---|---|
| FactSales | سطر بيع يومي | Date, SKUKey, OutletKey, QtyCases, GrossSales, DiscountAmount, ReturnsValue, NetSales, COGS, IsPromo |
| FactInventory | snapshot أسبوعي | SnapshotDate, SKUKey, RegionKey, StockCases, ExpiryDate |
| FactDistribution | شهر × منفذ × فئة | MonthStart, OutletKey, CategoryKey, IsStocked, IsOutOfStock |
| Targets | شهر × منطقة × فئة | MonthStart, RegionKey, CategoryKey, TargetNetSales, TargetVolumeCases |
| DimDate | يوم | Date, Year, MonthNo, MonthName, YearMonth, Quarter, MonthStart |
| DimProduct | صنف | SKUKey, SKU, ProductName, CategoryKey, Brand, PackSize, UnitCost, ListPricePerCase |
| DimCategory | فئة | CategoryKey, Category |
| DimOutlet | منفذ | OutletKey, Outlet, Channel, RegionKey, IsUniverse, SalesWeight |
| DimRegion | منطقة | RegionKey, Region |

القيم النصية في البيانات بالإنجليزي (Beverages, Dairy, Modern Trade...) عشان DAX والفرز يبقوا نضاف، والعناوين العربية على مستوى التقرير. البراندات generic: Brand A/B/C. المناطق: Greater Cairo, Alexandria, Delta, Upper Egypt, Canal & Sinai. القنوات: Modern Trade, Traditional Trade, Wholesale, E-commerce.

### سكريبت التوليد (Python)

الأنماط المقصودة: موسمية صيف للمشروبات، ذروة رمضان للألبان والسناكس والمجمدات، بروموشن بيرفع الحجم وبياكل الهامش، فجوات توزيع في التجارة التقليدية والصعيد، وأصناف بطيئة في ذيل كل فئة. البذرة ثابتة عشان النتائج تتكرر.

```python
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
```

```python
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
```

```python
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
    df.to_csv(f"{name}.csv", index=False, encoding="utf-8-sig")
print({k: len(v) for k, v in
       dict(FactSales=FactSales, FactDistribution=FactDistribution,
            FactInventory=FactInventory, Targets=Targets).items()})
```

أحجام متوقعة: FactSales حوالي 300 ألف سطر، FactDistribution حوالي 58 ألف، FactInventory حوالي 25 ألف، Targets حوالي 720. دي أحجام مريحة لـ Power BI Desktop وبتدي أرقام مستقرة.

**الاستيراد:** Home ← Get data ← Text/CSV لكل ملف، وبعدين Transform Data واتأكد من الأنواع: التواريخ Date، والمفاتيح Whole Number، والمبالغ Decimal Number، وIsPromo نوع Logical، وIsStocked/IsOutOfStock/IsUniverse أعداد صحيحة 0/1. شيل أي أعمدة زيادة، وسمّي الجداول بنفس أسماء الملفات بالظبط عشان DAX اللي جاي يشتغل من غير تعديل.

## 3. الـ Star Schema والعلاقات

```text
DimDate ──────┬──< FactSales >── DimProduct >── DimCategory
              ├──< FactInventory >── DimProduct
              ├──< FactDistribution >── DimCategory
              └──< Targets >── DimCategory
DimRegion ────┬──< DimOutlet ──< FactSales / FactDistribution
              ├──< FactInventory
              └──< Targets
```

جدول التاريخ اعمله بـ DAX مش CSV، من Modeling ← New table:

```dax
DimDate =
ADDCOLUMNS (
    CALENDAR ( DATE ( 2025, 1, 1 ), DATE ( 2026, 12, 31 ) ),
    "Year", YEAR ( [Date] ),
    "MonthNo", MONTH ( [Date] ),
    "MonthName", FORMAT ( [Date], "mmm yyyy" ),
    "YearMonth", FORMAT ( [Date], "yyyy-mm" ),
    "Quarter", "Q" & FORMAT ( [Date], "Q" ),
    "MonthStart", DATE ( YEAR ( [Date] ), MONTH ( [Date] ), 1 ),
    "WeekNo", WEEKNUM ( [Date], 2 )
)
```

بعدين: حدد DimDate ← Mark as date table على عمود Date، واعمل Sort by column لعمود MonthName على YearMonth.

### العلاقات (كلها One-to-Many، اتجاه فلترة Single)

| من (One) | إلى (Many) | ملحوظة |
|---|---|---|
| DimDate[Date] | FactSales[Date] | |
| DimDate[Date] | FactInventory[SnapshotDate] | |
| DimDate[Date] | FactDistribution[MonthStart] | |
| DimDate[Date] | Targets[MonthStart] | |
| DimProduct[SKUKey] | FactSales[SKUKey] | |
| DimProduct[SKUKey] | FactInventory[SKUKey] | |
| DimCategory[CategoryKey] | DimProduct[CategoryKey] | snowflake خفيف مقبول هنا |
| DimCategory[CategoryKey] | FactDistribution[CategoryKey] | |
| DimCategory[CategoryKey] | Targets[CategoryKey] | |
| DimOutlet[OutletKey] | FactSales[OutletKey] | |
| DimOutlet[OutletKey] | FactDistribution[OutletKey] | |
| DimRegion[RegionKey] | DimOutlet[RegionKey] | فلتر المنطقة يوصل للمبيعات عبر المنافذ |
| DimRegion[RegionKey] | FactInventory[RegionKey] | |
| DimRegion[RegionKey] | Targets[RegionKey] | |

قواعد الموديل: مفيش علاقات bidirectional، مفيش علاقة مباشرة بين جدولين fact، وكل المفاتيح (SKUKey, OutletKey, RegionKey, CategoryKey) تتعمل Hide in report view. اعمل جدول فاضي اسمه `_Measures` (Enter data بعمود واحد وبعدين احذف العمود) وحط فيه كل الـ measures، ووزعها على display folders زي ترتيب قسم 4. الفلاتر اللي هتستخدمها: DimDate[YearMonth] للفترة، DimRegion[Region]، DimOutlet[Channel]، DimCategory[Category].

نقطة مهمة: التارجت مش متقسم على قنوات، فلو فلترت قناة معينة المقارنة بالتارجت تبقى مضللة. عشان كده measure التارجت تحت بيرجع BLANK لما فيه فلتر قناة، بدل ما يعرض نسبة غلط.

## 4. مكتبة DAX (جاهزة للنسخ)

كل measure يتحط في جدول `_Measures` وفي الـ display folder المكتوب في عنوان القسم. التنسيقات: المبالغ `#,##0` مع كلمة EGP في العنوان، والنسب `0.0%`، وفروق النقط المئوية (pp) بتنسيق `+0.0%;-0.0%` وتتسمى pp في العنوان.

| Folder | Measures |
|---|---|
| 01 Base | Net/Gross Sales, Discount, Volume, COGS, Margin, Returns |
| 02 Target & Time | Target, Attainment, vs LY, YTD, Rolling 3M |
| 03 Price-Volume-Mix | Sales Change, Price/Volume/Mix Effect |
| 04 Distribution | Numeric/Weighted Distribution, Active Outlets, OOS |
| 05 Promotion | Promo Sales, Uplift, Incremental, ROI, Dilution |
| 06 Inventory | Stock, Days of Cover, Slow Mover, Expiry Risk |
| 07 Ranking | Share, SKU Rank, Pareto Cumulative, ABC |
| 08 Alerts | Status labels + colors للتنسيق الشرطي |

### 4.1 الأساسيات — Folder: 01 Base

```dax
Net Sales = SUM ( FactSales[NetSales] )
Gross Sales = SUM ( FactSales[GrossSales] )
Discount Amount = SUM ( FactSales[DiscountAmount] )
Discount % = DIVIDE ( [Discount Amount], [Gross Sales] )
Volume Cases = SUM ( FactSales[QtyCases] )
COGS = SUM ( FactSales[COGS] )
Gross Margin = [Net Sales] - [COGS]
Margin % = DIVIDE ( [Gross Margin], [Net Sales] )
Avg Net Price per Case = DIVIDE ( [Net Sales], [Volume Cases] )
Returns Value = SUM ( FactSales[ReturnsValue] )
Returns % = DIVIDE ( [Returns Value], [Gross Sales] )
```

ملحوظة تعريف: Net Sales في البيانات = Gross − Discount − Returns، والهامش هنا gross margin قبل مصاريف التشغيل والتوزيع. اكتب التعريف ده في tooltip الكارت عشان محدش يفسره net profit.

### 4.2 التارجت والزمن — Folder: 02 Target & Time

```dax
Target Net Sales =
IF ( ISFILTERED ( DimOutlet[Channel] ), BLANK (),
     SUM ( Targets[TargetNetSales] ) )

Target Volume Cases =
IF ( ISFILTERED ( DimOutlet[Channel] ), BLANK (),
     SUM ( Targets[TargetVolumeCases] ) )

Attainment % = DIVIDE ( [Net Sales], [Target Net Sales] )
Gap to Target = [Net Sales] - [Target Net Sales]
vs Target % = DIVIDE ( [Net Sales] - [Target Net Sales], [Target Net Sales] )
Volume Attainment % = DIVIDE ( [Volume Cases], [Target Volume Cases] )
```

```dax
Net Sales LY =
CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
    SAMEPERIODLASTYEAR ( DimDate[Date] ) )

Volume Cases LY =
CALCULATE ( [Volume Cases], REMOVEFILTERS ( DimDate ),
    SAMEPERIODLASTYEAR ( DimDate[Date] ) )

Margin % LY =
CALCULATE ( [Margin %], REMOVEFILTERS ( DimDate ),
    SAMEPERIODLASTYEAR ( DimDate[Date] ) )

vs LY % = DIVIDE ( [Net Sales] - [Net Sales LY], [Net Sales LY] )
Volume vs LY % =
DIVIDE ( [Volume Cases] - [Volume Cases LY], [Volume Cases LY] )
Margin pp vs LY = [Margin %] - [Margin % LY]

Net Sales YTD =
CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
    DATESYTD ( DimDate[Date] ) )

Net Sales Rolling 3M =
CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
    DATESINPERIOD ( DimDate[Date], MAX ( DimDate[Date] ), -3, MONTH ) )
```

ليه `REMOVEFILTERS ( DimDate )`؟ لأن فلتر الفترة على YearMonth، ومن غير إزالته فلتر الشهر الحالي هيفضل مطبق على فترة السنة اللي فاتت والنتيجة ترجع فاضية. دوال الزمن بتتقيّم في السياق الأصلي الأول، فهي عارفة الفترة المختارة، وبعدين الإزالة بتمنع التعارض. دي أهم حيلة في المكتبة كلها.

Sparklines: في matrix حط DimDate[YearMonth] على محور الـ sparkline و[Net Sales] كقيمة، أو line chart صغير جوه كارت الـ KPI الجديد. متعملش measure مخصوص للـ sparkline.

### 4.3 تحليل السعر / الحجم / المزيج — Folder: 03 Price-Volume-Mix

الفكرة: فرق المبيعات عن السنة اللي فاتت بيتفكك لثلاثة: أثر سعر (نفس الأصناف أغلى/أرخص)، أثر حجم (كراتين أكتر بنفس متوسط السعر القديم)، وأثر مزيج (المبيعات اتحركت لأصناف أغلى أو أرخص). الأصناف الجديدة أو الموقوفة أثرها بيقع في المزيج.

```dax
Sales Change vs LY = [Net Sales] - [Net Sales LY]

Price Effect =
SUMX (
    VALUES ( DimProduct[SKUKey] ),
    VAR SalesCY = [Net Sales]
    VAR VolCY = [Volume Cases]
    VAR SalesLY =
        CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
            SAMEPERIODLASTYEAR ( DimDate[Date] ) )
    VAR VolLY =
        CALCULATE ( [Volume Cases], REMOVEFILTERS ( DimDate ),
            SAMEPERIODLASTYEAR ( DimDate[Date] ) )
    RETURN
        IF ( VolCY = 0 || VolLY = 0, 0,
             ( DIVIDE ( SalesCY, VolCY ) - DIVIDE ( SalesLY, VolLY ) ) * VolCY )
)

Volume Effect =
( [Volume Cases] - [Volume Cases LY] )
    * DIVIDE ( [Net Sales LY], [Volume Cases LY] )

Mix Effect = [Sales Change vs LY] - [Price Effect] - [Volume Effect]
```

أثر المزيج هنا residual (الباقي) عشان الـ waterfall يقفل بالظبط: مبيعات LY + حجم + سعر + مزيج = مبيعات الفترة الحالية. لو الرقم طلع سالب وكبير، معناه النمو جاي من أصناف أرخص أو بروموشن تقيل — وده سؤال بيزنس في حد ذاته.

### 4.4 التوزيع — Folder: 04 Distribution

التوزيع العددي: نسبة المنافذ اللي بتخزن الفئة. التوزيع الموزون: نفس المنافذ بس موزونة بأهميتها البيعية (SalesWeight هنا بديل مبسط عن حصة المنفذ من مبيعات الفئة في السوق، وهو التعريف الحقيقي في بيانات Nielsen). الموزون دايمًا أهم: 80% عددي في منافذ صغيرة أضعف من 60% موزون في منافذ كبيرة.

```dax
Universe Outlets =
CALCULATE ( COUNTROWS ( DimOutlet ), DimOutlet[IsUniverse] = 1 )

Stocked Outlets =
VAR LatestMonth = MAX ( FactDistribution[MonthStart] )
RETURN
    CALCULATE ( DISTINCTCOUNT ( FactDistribution[OutletKey] ),
        FactDistribution[IsStocked] = 1,
        FactDistribution[MonthStart] = LatestMonth )

Numeric Distribution % = DIVIDE ( [Stocked Outlets], [Universe Outlets] )

Universe Weight =
CALCULATE ( SUM ( DimOutlet[SalesWeight] ), DimOutlet[IsUniverse] = 1 )

Stocked Outlet Weight =
VAR LatestMonth = MAX ( FactDistribution[MonthStart] )
RETURN
    CALCULATE (
        SUMX ( VALUES ( FactDistribution[OutletKey] ),
            LOOKUPVALUE ( DimOutlet[SalesWeight],
                DimOutlet[OutletKey], FactDistribution[OutletKey] ) ),
        FactDistribution[IsStocked] = 1,
        FactDistribution[MonthStart] = LatestMonth )

Weighted Distribution % =
DIVIDE ( [Stocked Outlet Weight], [Universe Weight] )

Active Outlets = DISTINCTCOUNT ( FactSales[OutletKey] )
Active Outlet % = DIVIDE ( [Active Outlets], [Universe Outlets] )

Out-of-Stock Outlets =
VAR LatestMonth = MAX ( FactDistribution[MonthStart] )
RETURN
    CALCULATE ( DISTINCTCOUNT ( FactDistribution[OutletKey] ),
        FactDistribution[IsStocked] = 1,
        FactDistribution[IsOutOfStock] = 1,
        FactDistribution[MonthStart] = LatestMonth )

Out-of-Stock % = DIVIDE ( [Out-of-Stock Outlets], [Stocked Outlets] )
```

استخدام أحدث شهر في الفترة المختارة مقصود: التوزيع snapshot مش مجموع، فجمع الشهور يضخّم الرقم. في جدول الفئات، سطر الإجمالي معناه "منافذ بتخزن أي فئة"، مش متوسط الفئات — وضّح ده في عنوان الجدول.

### 4.5 البروموشن — Folder: 05 Promotion

```dax
Promo Net Sales =
CALCULATE ( [Net Sales], FactSales[IsPromo] = TRUE () )
Non-Promo Net Sales =
CALCULATE ( [Net Sales], FactSales[IsPromo] = FALSE () )
% Sales on Promo = DIVIDE ( [Promo Net Sales], [Net Sales] )

Promo Volume Cases =
CALCULATE ( [Volume Cases], FactSales[IsPromo] = TRUE () )
Non-Promo Volume Cases =
CALCULATE ( [Volume Cases], FactSales[IsPromo] = FALSE () )

Promo Margin % =
CALCULATE ( [Margin %], FactSales[IsPromo] = TRUE () )
Non-Promo Margin % =
CALCULATE ( [Margin %], FactSales[IsPromo] = FALSE () )
Margin Dilution pp = [Promo Margin %] - [Non-Promo Margin %]

Promo Discount % =
CALCULATE ( [Discount %], FactSales[IsPromo] = TRUE () )
Promo Spend (Discount) =
CALCULATE ( [Discount Amount], FactSales[IsPromo] = TRUE () )
```

الـ uplift والـ ROI محتاجين baseline: هنا بنقارن متوسط الحجم اليومي في أيام البروموشن بمتوسطه في الأيام العادية لنفس الفلترة الحالية. ده تقدير تقريبي (الاسم فيه est. عمدًا)؛ القياس الأدق بيحتاج أسابيع مقارنة متطابقة لكل صنف أو نموذج baseline بياخد الموسمية في الاعتبار.

```dax
Promo Active Days =
CALCULATE ( DISTINCTCOUNT ( FactSales[Date] ), FactSales[IsPromo] = TRUE () )
Non-Promo Active Days =
CALCULATE ( DISTINCTCOUNT ( FactSales[Date] ), FactSales[IsPromo] = FALSE () )

Promo Uplift % (est.) =
VAR PromoDaily = DIVIDE ( [Promo Volume Cases], [Promo Active Days] )
VAR BaseDaily = DIVIDE ( [Non-Promo Volume Cases], [Non-Promo Active Days] )
RETURN DIVIDE ( PromoDaily - BaseDaily, BaseDaily )

Incremental Volume (est.) =
VAR BaseDaily = DIVIDE ( [Non-Promo Volume Cases], [Non-Promo Active Days] )
RETURN [Promo Volume Cases] - BaseDaily * [Promo Active Days]

Incremental Margin (est.) =
VAR PromoMarginPerCase =
    DIVIDE ( CALCULATE ( [Gross Margin], FactSales[IsPromo] = TRUE () ),
             [Promo Volume Cases] )
RETURN [Incremental Volume (est.)] * PromoMarginPerCase

Promo ROI (est.) =
DIVIDE ( [Incremental Margin (est.)] - [Promo Spend (Discount)],
         [Promo Spend (Discount)] )
```

تعريف الـ ROI هنا: (هامش إضافي تقديري − خصم البروموشن) ÷ خصم البروموشن. شركات تانية بتعرفه هامش إضافي ÷ إنفاق من غير طرح، فاكتب تعريفك في الـ tooltip. ولاحظ إن الإنفاق هنا هو الخصم بس؛ أي trade spend إضافي (رسوم عرض، إعلانات) مش في البيانات ولازم يدخل في الحساب الحقيقي.

### 4.6 المخزون — Folder: 06 Inventory

المخزون snapshot: بناخد أحدث أسبوع في الفترة المختارة، مش مجموع الأسابيع. أيام التغطية = مخزون حالي ÷ متوسط البيع اليومي آخر 90 يوم.

```dax
Stock Cases =
VAR LatestSnapshot = MAX ( FactInventory[SnapshotDate] )
RETURN
    CALCULATE ( SUM ( FactInventory[StockCases] ),
        FactInventory[SnapshotDate] = LatestSnapshot )

Stock Value =
VAR LatestSnapshot = MAX ( FactInventory[SnapshotDate] )
RETURN
    CALCULATE (
        SUMX ( FactInventory,
            FactInventory[StockCases] * RELATED ( DimProduct[UnitCost] ) ),
        FactInventory[SnapshotDate] = LatestSnapshot )

Avg Daily Volume (L90D) =
VAR EndDate = MAX ( DimDate[Date] )
RETURN
    DIVIDE (
        CALCULATE ( [Volume Cases], REMOVEFILTERS ( DimDate ),
            DATESBETWEEN ( DimDate[Date], EndDate - 89, EndDate ) ),
        90 )

Days of Cover = DIVIDE ( [Stock Cases], [Avg Daily Volume (L90D)] )

Near Expiry Cases =
VAR LatestSnapshot = MAX ( FactInventory[SnapshotDate] )
RETURN
    CALCULATE ( SUM ( FactInventory[StockCases] ),
        FactInventory[SnapshotDate] = LatestSnapshot,
        FactInventory[ExpiryDate] >= LatestSnapshot,
        FactInventory[ExpiryDate] <= LatestSnapshot + 60 )

Expiry Risk % = DIVIDE ( [Near Expiry Cases], [Stock Cases] )
```

```dax
SKUs with Stock =
COUNTROWS ( FILTER ( VALUES ( DimProduct[SKUKey] ), [Stock Cases] > 0 ) )

Slow Mover SKUs =
COUNTROWS (
    FILTER ( VALUES ( DimProduct[SKUKey] ),
        VAR Stock = [Stock Cases]
        VAR Cover = [Days of Cover]
        RETURN Stock > 0 && ( ISBLANK ( Cover ) || Cover > 90 ) ) )

Slow Mover % = DIVIDE ( [Slow Mover SKUs], [SKUs with Stock] )
```

صنف عنده مخزون ومفيش مبيعات آخر 90 يوم تغطيته BLANK، وده أسوأ slow mover مش أخفهم، عشان كده الشرط بيحسبه. عتبة 90 يوم قرار بيزنس مش قانون: الألبان والمجمدات عتبتها أقل بكتير من العناية المنزلية.

### 4.7 الترتيب وPareto وABC — Folder: 07 Ranking

```dax
Sales Share % =
DIVIDE ( [Net Sales],
    CALCULATE ( [Net Sales], ALL ( DimProduct ), ALL ( DimCategory ) ) )

Share of Total Sales % =
DIVIDE ( [Net Sales],
    CALCULATE ( [Net Sales], ALL ( DimRegion ), ALL ( DimOutlet ),
        ALL ( DimProduct ), ALL ( DimCategory ) ) )

SKU Rank =
RANKX ( ALL ( DimProduct ), [Net Sales], , DESC, DENSE )

Cumulative Sales % (Pareto) =
VAR CurrentSales = [Net Sales]
VAR AllSKUs =
    ADDCOLUMNS ( ALL ( DimProduct ), "@Sales", [Net Sales] )
RETURN
    DIVIDE (
        SUMX ( FILTER ( AllSKUs, [@Sales] >= CurrentSales ), [@Sales] ),
        SUMX ( AllSKUs, [@Sales] ) )

ABC Class =
VAR Cum = [Cumulative Sales % (Pareto)]
RETURN
    IF ( ISBLANK ( Cum ), BLANK (),
        IF ( Cum <= 0.80, "A", IF ( Cum <= 0.95, "B", "C" ) ) )
```

Sales Share % للإجمالي من غير فلتر منتج/فئة (تنفع في جدول فئات أو أصناف)، وShare of Total Sales % للخلية في مصفوفة منطقة×قناة (بتشيل فلتر المنطقة والقناة كمان وتبقي الفترة بس). ترتيب SKU وPareto بيحترموا فلتر الفئة المختار، يعني الترتيب داخل الفئة لو اخترت فئة. عند تساوي مبيعات صنفين، الـ cumulative بيحسبهم الاتنين كاملين، وده مقبول لتصنيف ABC.

### 4.8 التنبيهات والألوان — Folder: 08 Alerts

Measures بترجع نص حالة ولون hex، تربطها بالتنسيق الشرطي (Format ← Conditional formatting ← Field value) فتتغير الألوان مع الفلاتر تلقائيًا.

```dax
Attainment Status =
VAR a = [Attainment %]
RETURN
    IF ( ISBLANK ( a ), BLANK (),
        IF ( a >= 1, "● على الهدف",
            IF ( a >= 0.95, "● قريب — متابعة", "● خطر — تدخل" ) ) )

Attainment Color =
VAR a = [Attainment %]
RETURN
    IF ( ISBLANK ( a ), "#5C726B",
        IF ( a >= 1, "#0E7C66",
            IF ( a >= 0.95, "#D97706", "#C2410C" ) ) )

vs LY Color =
IF ( ISBLANK ( [vs LY %] ), "#5C726B",
    IF ( [vs LY %] >= 0, "#0E7C66", "#C2410C" ) )

OOS Status =
VAR o = [Out-of-Stock %]
RETURN
    IF ( ISBLANK ( o ), BLANK (),
        IF ( o <= 0.05, "● سليم",
            IF ( o <= 0.10, "● متابعة", "● نفاد مرتفع" ) ) )

Days of Cover Status =
VAR d = [Days of Cover]
RETURN
    IF ( ISBLANK ( d ), BLANK (),
        IF ( d < 14, "● خطر نفاد",
            IF ( d <= 60, "● سليم", "● مخزون زائد" ) ) )
```

العتبات دي نقطة بداية تتظبط مع البيزنس، مش حقائق. المهم إنها في مكان واحد (الـ measures) مش متبعترة في إعدادات كل visual.

## 5. بناء كل Visual قسم قسم

### الفلاتر وشريط التحكم

- أربعة slicers في الشريط العلوي: الفترة (DimDate[YearMonth]، dropdown أو tile)، المنطقة، القناة، الفئة. خلي الفترة single-select افتراضيًا على أحدث شهر، واسمح بالتعدد لو عايز ربع سنة.
- Sync slicers على كل الصفحات من View ← Sync slicers، وفعّل Filter pane بفلاتر الصفحة الافتراضية مخفية عن المستخدم النهائي لو هتنشر.
- أزرار bookmarks لعروض جاهزة: "الشهر الحالي"، "آخر 3 شهور"، "YTD". كل bookmark بيحفظ حالة slicer الفترة بس (شيل علامة Data من باقي العناصر في إعدادات الـ bookmark لو عايزه يغير الفترة فقط).

### كروت KPI (سؤال 1: هل بنحقق التارجت؟)

استخدم الـ **Card visual الجديد** (مش القديم): كل كارت فيه measure رئيسي وreference labels للـ deltas. الكروت الخمسة: Net Sales مع vs LY % وAttainment %، Attainment % مع Gap to Target وAttainment Status، Volume Cases مع Volume Attainment %، Margin % مع Margin pp vs LY، Weighted Distribution % مع Out-of-Stock %. لون الـ delta من vs LY Color / Attainment Color بتنسيق شرطي على لون الخط. حط sparkline من DimDate[YearMonth] × Net Sales في كارت المبيعات.

### سؤال 2: النمو جاي منين؟

Waterfall chart: Category فاضية وBreakdown مش مستخدم؛ الأسلوب العملي: اعمل جدول صغير بـ Enter data فيه أسماء الخطوات (LY, Volume, Price, Mix, Current) وmeasure بيختار القيمة بـ SWITCH، أو استخدم waterfall بـ measures متعددة على محور واحد من غير category. الأبسط والأضمن: bar chart أفقي بأربعة measures (Net Sales LY، Volume Effect، Price Effect، Mix Effect) مع data labels، وخط إجمالي Net Sales ككارت جنبه. لو عايز waterfall حقيقي، جدول الخطوات + SWITCH هو الطريق:

```dax
PVM Step Value =
SWITCH ( SELECTEDVALUE ( PVM_Steps[Step] ),
    "LY", [Net Sales LY],
    "Volume", [Volume Effect],
    "Price", [Price Effect],
    "Mix", [Mix Effect],
    "Current", [Net Sales] )
```

مع عمود ترتيب في PVM_Steps وSort by column، وفعّل خيار Total للأخير في إعدادات الـ waterfall.

### سؤال 3: أي فئات وأصناف بتكسب؟

Bar chart أفقي للفئات بـ Net Sales وتلوين شرطي بـ Margin % (color scale teal فاتح لغامق)، وdata labels بالمبيعات وحصة الفئة Sales Share %. تحته أو جنبه جدول أصناف: SKU، ProductName، Category، Net Sales، Sales Share %، Margin %، SKU Rank، ABC Class، مع data bars على المبيعات وتنسيق شرطي على الهامش. رتب الجدول بالمبيعات تنازلي وخلي Top 15 بفلتر visual-level، وdrillthrough من أي صنف لصفحة SKU.

### سؤال 4: التوزيع والنفاد

جدول أو matrix فئات × مناطق فيه Weighted Distribution % وNumeric Distribution % وOut-of-Stock %، بتنسيق شرطي color scale على الموزون وOOS Status كنص. الفجوة بين العددي والموزون هي القصة: عددي عالي وموزون واطي يعني موجودين في منافذ صغيرة وغايبين عن الكبيرة.

### سؤال 5: البروموشن بيكسب؟

كروت صغيرة: % Sales on Promo، Promo Uplift % (est.)، Promo ROI (est.)، Margin Dilution pp. وbar chart فئات بـ Promo ROI مع خط صفر واضح، وscatter اختياري: كل نقطة فئة، X هو uplift وY هو ROI وحجم النقطة Promo Net Sales. الفئة اللي uplift عالي وROI سالب بتشتري حجم بالهامش.

### سؤال 6: المخزون سليم؟

كروت: Stock Value، Days of Cover مع Days of Cover Status، Slow Mover %، Expiry Risk %، Returns %. وجدول أصناف بطيئة: SKU، Category، Stock Cases، Days of Cover، Expiry Risk %، مرتب بالتغطية تنازلي وTop 15. تنسيق شرطي على Days of Cover: أقل من 14 amber (خطر نفاد)، فوق 90 برتقالي (زائد).

### سؤال 7: منطقة × قناة

Matrix: صفوف DimRegion[Region]، أعمدة DimOutlet[Channel]، قيم Net Sales وvs LY % وMargin %، مع Share of Total Sales % في الـ tooltip. تنسيق شرطي color scale على vs LY % (برتقالي لسالب، teal لموجب، ونقطة المنتصف صفر). عمود الإجمالي هيبين Attainment % على مستوى المنطقة، وخلايا القنوات هتبقى فاضية في التارجت عمدًا لأن التارجت مش متقسم قنوات.

### سؤال 8: قرارات النهارده

جدول أو كروت نصية مبنية على measures الحالة: أضعف منطقة attainment، أعلى فئة نفاد، أصناف slow mover فوق العتبة، فئات ROI سالب. عمليًا: matrix صغير منطقة × Attainment Status وAttainment % مرتب تصاعدي، وجنبه جدول فئات × OOS Status وPromo ROI. كل سطر قرار بصيغة "المشكلة + الرقم + الإجراء المقترح" في عنوان القسم أو textbox ثابت بيتحدث يدويًا مع كل فترة — متدّعيش إنه توصيات تلقائية.

### Drillthrough وTooltips والموبايل

- صفحة SKU drillthrough: حط DimProduct[SKU] في Drillthrough filters، وفيها line chart مبيعات شهرية، كروت هامش وتوزيع ومخزون، وجدول مناطق. نفس النمط لصفحة Region وPromotion.
- صفحة tooltip واحدة فيها تعريفات KPI الأساسية، واربطها بكروت الصفحة الرئيسية.
- Mobile layout من View ← Mobile layout: رتب الكروت عموديًا بنفس ترتيب الأسئلة، وشيل الجداول العريضة أو صغّر أعمدتها. جرّب على موبايلك فعليًا قبل ما تعتبرها خلصت.
- Decomposition tree أو Key influencers اختياري في صفحة استكشاف منفصلة (تحليل Net Sales بالفئة والمنطقة والقناة)، مش في الصفحة التنفيذية.

## 6. ترندات التصميم مطبقة في Power BI

- **الكارت الجديد** بدل القديم: reference labels وsparklines جوه الكارت نفسه، فالكارت بيحكي قصة مش رقم لوحده.
- **حواف دائرية وظلال خفيفة**: من Format لكل visual فعّل Border بـ radius 12 وShadow خفيف، وخلفية الصفحة رمادي مائل للأخضر فالكروت البيضاء تطفو فوقها.
- **تسمية مباشرة** بدل legends: data labels على الأعمدة، وأسماء الفئات على المحور، وشيل أي legend ممكن يتفهم من العنوان.
- **Small multiples**: line chart مبيعات شهرية مقسم بالفئة (small multiples على DimCategory[Category]) بدل خطوط متشابكة بألوان كتير.
- **Sparklines في الـ matrix**: جدول فئات فيه عمود sparkline لاتجاه 12 شهر جنب الرقم الحالي.
- **Field parameter لتبديل الـ metric**: Modeling ← New parameter ← Fields، اختار Net Sales وVolume Cases وGross Margin وMargin %، وحط الـ slicer الناتج فوق bar chart الفئات فيبدّل المقياس من غير ما تكرر الصفحة.
- **Calculation group (متقدم، اختياري)**: مجموعة "Time Comparison" بعناصر Current وvs LY % وvs Target % باستخدام SELECTEDMEASURE، بتتعمل من Tabular Editor أو أدوات خارجية. مثال عنصر vs LY %:

```dax
DIVIDE (
    SELECTEDMEASURE ()
        - CALCULATE ( SELECTEDMEASURE (), REMOVEFILTERS ( DimDate ),
            SAMEPERIODLASTYEAR ( DimDate[Date] ) ),
    CALCULATE ( SELECTEDMEASURE (), REMOVEFILTERS ( DimDate ),
        SAMEPERIODLASTYEAR ( DimDate[Date] ) ) )
```

### ملف Theme جاهز للاستيراد

احفظه باسم `fmcg-theme.json` وبعدين View ← Themes ← Browse for themes:

```json
{
  "name": "FMCG Teal Amber",
  "dataColors": ["#0E7C66","#D97706","#2A9D8F","#E9C46A",
                 "#457B9D","#C2410C","#7FB3A8","#8D6E63"],
  "background": "#F4F7F6",
  "foreground": "#1A2B27",
  "tableAccent": "#0E7C66",
  "textClasses": {
    "title":  { "fontFace": "Segoe UI Semibold", "fontSize": 14,
                "color": "#0B3B34" },
    "label":  { "fontFace": "Segoe UI", "fontSize": 10,
                "color": "#5C726B" },
    "callout": { "fontFace": "Segoe UI Semibold", "fontSize": 28,
                 "color": "#0B3B34" }
  },
  "visualStyles": {
    "*": { "*": {
      "border": [{ "show": true, "color": { "solid": { "color": "#DCE8E3" } },
                   "radius": 12 }],
      "dropShadow": [{ "show": true }]
    } }
  }
}
```

للنسخة الداكنة بدّل background لـ `#0E1B18` وforeground لـ `#EAF2EF` وألوان العناوين للقيم الداكنة في جدول قسم 1، واحفظها ملف تاني. متخلطش الاتنين في صفحة واحدة.

## 7. Checklist التحقق قبل ما تعتبرها خلصت

- **مطابقة إجماليات**: مجموع Net Sales في Power BI لفترة محددة يساوي مجموع CSV في Excel pivot أو Python groupby لنفس الفترة. اعملها لشهر واحد وفئة واحدة على الأقل.
- **اتساق الفلاتر**: غيّر كل فلتر لوحده واتأكد إن كل الأقسام اتحركت، وإن Attainment بيختفي (BLANK) لما تختار قناة، وإن التوزيع والمخزون بياخدوا أحدث snapshot مش مجموع.
- **فحص DAX يدوي**: احسب Attainment وMargin % وWeighted Distribution لفئة واحدة بإيدك من جدول خام وقارن.
- **الـ waterfall بيقفل**: LY + Volume + Price + Mix = Current بالظبط في أي فلترة.
- **أداء**: مفيش علاقات bidirectional، المفاتيح مخفية، الأعمدة النصية عالية التكرار (Outlet) مش مستخدمة في visuals رئيسية، وPerformance Analyzer مفيهوش visual بياخد ثواني.
- **إمكانية وصول**: تباين النص على الخلفية كافي، الـ deltas معاها سهم أو إشارة مش لون بس، وحجم الخط لا يقل عن 10.
- **موبايل**: افتح Mobile layout وجرّب فعليًا على التليفون، خصوصًا الجداول والمصفوفة.

## 8. تقديمها في البورتفوليو والمقابلة

### التقديم الصادق

سمّيها "FMCG Commercial Dashboard — synthetic case study" واكتب في وصفها: بيانات مولّدة بسكريبت Python بأنماط موسمية وبروموشن وتوزيع واقعية، star schema في Power BI، ومكتبة DAX من حوالي 50 measure. اللي بتثبته: فهمك لمؤشرات FMCG وبناء موديل وDAX وتصميم تنفيذي. اللي مش بتثبته: خبرة شغل داخل شركة FMCG، ومتقولش غير كده لو اتسألت.

### كلام دقيقتين (talk track)

"بنيت داشبورد تجارية لشركة FMCG ببيانات synthetic عشان أتدرب على مؤشرات القطاع قبل ما أدخله. الصفحة بتجاوب 8 أسئلة: بنبدأ بتحقيق التارجت مقابل الهدف والسنة اللي فاتت، وبعدين بنفكك النمو لسعر وحجم ومزيج عشان نعرف النمو حقيقي ولا مشترى بالخصم. بعدها بنشوف الفئات والأصناف بهامشها وتصنيف ABC، والتوزيع العددي والموزون ونفاد الرف، وعائد البروموشن مقابل تآكل الهامش، وصحة المخزون بأيام التغطية وبطيء الحركة، ومصفوفة منطقة في قناة لتحديد فين التدخل، وآخر حاجة قرارات مبنية على التنبيهات. الموديل star schema، والـ DAX فيه time intelligence وتحليل سعر-حجم-مزيج وPareto، وكل تعريف KPI موثق في الـ tooltips."

### أسئلة مقابلة محتملة وإجابات قصيرة

**الفرق بين التوزيع العددي والموزون؟** العددي نسبة المنافذ اللي بتخزن المنتج من كل المنافذ. الموزون نفس النسبة بس كل منفذ بوزن حصته من مبيعات الفئة، فبيقيس الوصول للمستهلك فعليًا. عددي عالي وموزون واطي يعني حاضرين في منافذ صغيرة وغايبين عن اللي بيبيعوا.

**بتحسب عائد البروموشن إزاي؟** بنقارن الحجم الفعلي وقت البروموشن بـ baseline متوقع من غيره، الفرق هو الحجم الإضافي، ونضربه في هامش الكرتونة وقت البروموشن عشان الهامش الإضافي، ونقارنه بإنفاق البروموشن (خصم زائد أي trade spend). ولازم نراقب تآكل الهامش ونسبة المبيعات على بروموشن، لأن uplift عالي مع ROI سالب يعني بنشتري حجم.

**أيام التغطية معناها إيه؟** المخزون الحالي مقسوم على متوسط البيع اليومي، يعني المخزون يكفي كام يوم بالمعدل الحالي. واطية قوي خطر نفاد، وعالية قوي رأس مال مجمد وخطر انتهاء صلاحية، والعتبة بتختلف حسب الفئة.

**ليه النمو ممكن يكون مضلل؟** لو جاي من السعر بس والحجم نازل، أو من مزيج أرخص وبروموشن تقيل بياكل الهامش. عشان كده بنفككه سعر/حجم/مزيج وبنبص على الهامش مع المبيعات دايمًا.

**إيه حدود المشروع ده؟** البيانات synthetic والـ baseline بتاع البروموشن تقديري، والتوزيع الموزون بوزن منفذ مبسط مش حصة فئة سوقية حقيقية. في شغل حقيقي هحتاج بيانات sell-out وtrade spend كاملة وأتحقق من التعريفات مع فريق المبيعات قبل النشر.

### ما لا يُقال

متدّعيش خبرة FMCG، ولا أرقام من شركة حقيقية، ولا إن الداشبورد اتنشرت واتستخدمت في قرارات فعلية. قيمتها إنها بتوري طريقة تفكيرك وأدواتك، وده كفاية لو اتقدمت بصدق.

## 9. ترتيب البناء في 4 جلسات

| الجلسة | الوقت | الشغل | علامة الإنجاز |
|---|---|---|---|
| 1 | 60–90 د | تشغيل سكريبت البيانات، استيراد CSV، DimDate، العلاقات، إخفاء المفاتيح | الموديل بيعدي فحص العلاقات ومفيش bidirectional |
| 2 | 60–90 د | كل measures قسم 4 في folders، تنسيقاتها، فحص يدوي لثلاثة منها | Attainment وMargin وWeighted Distribution مطابقين لحساب يدوي |
| 3 | 60–90 د | الثيم، الفلاتر، كروت KPI، أقسام النمو والفئات والتوزيع والبروموشن | الصفحة بتجاوب أول 5 أسئلة والفلاتر بتحرك كل حاجة |
| 4 | 60–90 د | المخزون، مصفوفة منطقة×قناة، القرارات، drillthrough، موبايل، checklist قسم 7 | كل بنود التحقق عدّت والنسخة شغالة على التليفون |

بعد الجلسة الرابعة، الخطوة اللي تحوّلها لمشروع بورتفوليو فعلي: ارفع السكريبت وملف PBIX وREADME بيشرح الأسئلة الثمانية وتعريفات الـ KPI على GitHub، مع تنبيه واضح إن البيانات synthetic. أي نشر على LinkedIn يبقى بنص تراجعه وتوافق عليه الأول.
