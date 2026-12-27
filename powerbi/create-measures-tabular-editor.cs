// FMCG Dashboard — Tabular Editor script
// Creates all measures in _Measures table with folders and formats.
// Run in Tabular Editor connected to your Power BI Desktop model:
// Advanced Scripting > paste this > Run (F5), then Save (Ctrl+S) to push to Power BI.

var measuresTable = Model.Tables.FirstOrDefault(t => t.Name == "_Measures");
if (measuresTable == null) { measuresTable = Model.AddTable("_Measures"); }

// DimDate calculated table (skip if it already exists)
if (Model.Tables.FirstOrDefault(t => t.Name == "DimDate") == null)
{
    Model.AddCalculatedTable("DimDate", @"ADDCOLUMNS (
    CALENDAR ( DATE ( 2025, 1, 1 ), DATE ( 2026, 12, 31 ) ),
    ""Year"", YEAR ( [Date] ),
    ""MonthNo"", MONTH ( [Date] ),
    ""MonthName"", FORMAT ( [Date], ""mmm yyyy"" ),
    ""YearMonth"", FORMAT ( [Date], ""yyyy-mm"" ),
    ""Quarter"", ""Q"" & FORMAT ( [Date], ""Q"" ),
    ""MonthStart"", DATE ( YEAR ( [Date] ), MONTH ( [Date] ), 1 ),
    ""WeekNo"", WEEKNUM ( [Date], 2 )
)");
}

// 01 Base — Net Sales
var m1 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Net Sales");
if (m1 == null) { m1 = measuresTable.AddMeasure(@"Net Sales", @"SUM ( FactSales[NetSales] )", @"01 Base"); }
else { m1.Expression = @"SUM ( FactSales[NetSales] )"; m1.DisplayFolder = @"01 Base"; }
m1.FormatString = @"#,##0";

// 01 Base — Gross Sales
var m2 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Gross Sales");
if (m2 == null) { m2 = measuresTable.AddMeasure(@"Gross Sales", @"SUM ( FactSales[GrossSales] )", @"01 Base"); }
else { m2.Expression = @"SUM ( FactSales[GrossSales] )"; m2.DisplayFolder = @"01 Base"; }
m2.FormatString = @"#,##0";

// 01 Base — Discount Amount
var m3 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Discount Amount");
if (m3 == null) { m3 = measuresTable.AddMeasure(@"Discount Amount", @"SUM ( FactSales[DiscountAmount] )", @"01 Base"); }
else { m3.Expression = @"SUM ( FactSales[DiscountAmount] )"; m3.DisplayFolder = @"01 Base"; }
m3.FormatString = @"#,##0";

// 01 Base — Discount %
var m4 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Discount %");
if (m4 == null) { m4 = measuresTable.AddMeasure(@"Discount %", @"DIVIDE ( [Discount Amount], [Gross Sales] )", @"01 Base"); }
else { m4.Expression = @"DIVIDE ( [Discount Amount], [Gross Sales] )"; m4.DisplayFolder = @"01 Base"; }
m4.FormatString = @"0.0%";

// 01 Base — Volume Cases
var m5 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Volume Cases");
if (m5 == null) { m5 = measuresTable.AddMeasure(@"Volume Cases", @"SUM ( FactSales[QtyCases] )", @"01 Base"); }
else { m5.Expression = @"SUM ( FactSales[QtyCases] )"; m5.DisplayFolder = @"01 Base"; }
m5.FormatString = @"#,##0";

// 01 Base — COGS
var m6 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"COGS");
if (m6 == null) { m6 = measuresTable.AddMeasure(@"COGS", @"SUM ( FactSales[COGS] )", @"01 Base"); }
else { m6.Expression = @"SUM ( FactSales[COGS] )"; m6.DisplayFolder = @"01 Base"; }
m6.FormatString = @"#,##0";

// 01 Base — Gross Margin
var m7 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Gross Margin");
if (m7 == null) { m7 = measuresTable.AddMeasure(@"Gross Margin", @"[Net Sales] - [COGS]", @"01 Base"); }
else { m7.Expression = @"[Net Sales] - [COGS]"; m7.DisplayFolder = @"01 Base"; }
m7.FormatString = @"#,##0";

// 01 Base — Margin %
var m8 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Margin %");
if (m8 == null) { m8 = measuresTable.AddMeasure(@"Margin %", @"DIVIDE ( [Gross Margin], [Net Sales] )", @"01 Base"); }
else { m8.Expression = @"DIVIDE ( [Gross Margin], [Net Sales] )"; m8.DisplayFolder = @"01 Base"; }
m8.FormatString = @"0.0%";

// 01 Base — Avg Net Price per Case
var m9 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Avg Net Price per Case");
if (m9 == null) { m9 = measuresTable.AddMeasure(@"Avg Net Price per Case", @"DIVIDE ( [Net Sales], [Volume Cases] )", @"01 Base"); }
else { m9.Expression = @"DIVIDE ( [Net Sales], [Volume Cases] )"; m9.DisplayFolder = @"01 Base"; }
m9.FormatString = @"#,##0";

// 01 Base — Returns Value
var m10 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Returns Value");
if (m10 == null) { m10 = measuresTable.AddMeasure(@"Returns Value", @"SUM ( FactSales[ReturnsValue] )", @"01 Base"); }
else { m10.Expression = @"SUM ( FactSales[ReturnsValue] )"; m10.DisplayFolder = @"01 Base"; }
m10.FormatString = @"#,##0";

// 01 Base — Returns %
var m11 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Returns %");
if (m11 == null) { m11 = measuresTable.AddMeasure(@"Returns %", @"DIVIDE ( [Returns Value], [Gross Sales] )", @"01 Base"); }
else { m11.Expression = @"DIVIDE ( [Returns Value], [Gross Sales] )"; m11.DisplayFolder = @"01 Base"; }
m11.FormatString = @"0.0%";

// 02 Target & Time — Target Net Sales
var m12 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Target Net Sales");
if (m12 == null) { m12 = measuresTable.AddMeasure(@"Target Net Sales", @"IF ( ISFILTERED ( DimOutlet[Channel] ), BLANK (),
     SUM ( Targets[TargetNetSales] ) )", @"02 Target & Time"); }
else { m12.Expression = @"IF ( ISFILTERED ( DimOutlet[Channel] ), BLANK (),
     SUM ( Targets[TargetNetSales] ) )"; m12.DisplayFolder = @"02 Target & Time"; }
m12.FormatString = @"#,##0";

// 02 Target & Time — Target Volume Cases
var m13 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Target Volume Cases");
if (m13 == null) { m13 = measuresTable.AddMeasure(@"Target Volume Cases", @"IF ( ISFILTERED ( DimOutlet[Channel] ), BLANK (),
     SUM ( Targets[TargetVolumeCases] ) )", @"02 Target & Time"); }
else { m13.Expression = @"IF ( ISFILTERED ( DimOutlet[Channel] ), BLANK (),
     SUM ( Targets[TargetVolumeCases] ) )"; m13.DisplayFolder = @"02 Target & Time"; }
m13.FormatString = @"#,##0";

// 02 Target & Time — Attainment %
var m14 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Attainment %");
if (m14 == null) { m14 = measuresTable.AddMeasure(@"Attainment %", @"DIVIDE ( [Net Sales], [Target Net Sales] )", @"02 Target & Time"); }
else { m14.Expression = @"DIVIDE ( [Net Sales], [Target Net Sales] )"; m14.DisplayFolder = @"02 Target & Time"; }
m14.FormatString = @"0.0%";

// 02 Target & Time — Gap to Target
var m15 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Gap to Target");
if (m15 == null) { m15 = measuresTable.AddMeasure(@"Gap to Target", @"[Net Sales] - [Target Net Sales]", @"02 Target & Time"); }
else { m15.Expression = @"[Net Sales] - [Target Net Sales]"; m15.DisplayFolder = @"02 Target & Time"; }
m15.FormatString = @"#,##0";

// 02 Target & Time — vs Target %
var m16 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"vs Target %");
if (m16 == null) { m16 = measuresTable.AddMeasure(@"vs Target %", @"DIVIDE ( [Net Sales] - [Target Net Sales], [Target Net Sales] )", @"02 Target & Time"); }
else { m16.Expression = @"DIVIDE ( [Net Sales] - [Target Net Sales], [Target Net Sales] )"; m16.DisplayFolder = @"02 Target & Time"; }
m16.FormatString = @"0.0%";

// 02 Target & Time — Volume Attainment %
var m17 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Volume Attainment %");
if (m17 == null) { m17 = measuresTable.AddMeasure(@"Volume Attainment %", @"DIVIDE ( [Volume Cases], [Target Volume Cases] )", @"02 Target & Time"); }
else { m17.Expression = @"DIVIDE ( [Volume Cases], [Target Volume Cases] )"; m17.DisplayFolder = @"02 Target & Time"; }
m17.FormatString = @"0.0%";

// 02 Target & Time — Net Sales LY
var m18 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Net Sales LY");
if (m18 == null) { m18 = measuresTable.AddMeasure(@"Net Sales LY", @"CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
    SAMEPERIODLASTYEAR ( DimDate[Date] ) )", @"02 Target & Time"); }
else { m18.Expression = @"CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
    SAMEPERIODLASTYEAR ( DimDate[Date] ) )"; m18.DisplayFolder = @"02 Target & Time"; }
m18.FormatString = @"#,##0";

// 02 Target & Time — Volume Cases LY
var m19 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Volume Cases LY");
if (m19 == null) { m19 = measuresTable.AddMeasure(@"Volume Cases LY", @"CALCULATE ( [Volume Cases], REMOVEFILTERS ( DimDate ),
    SAMEPERIODLASTYEAR ( DimDate[Date] ) )", @"02 Target & Time"); }
else { m19.Expression = @"CALCULATE ( [Volume Cases], REMOVEFILTERS ( DimDate ),
    SAMEPERIODLASTYEAR ( DimDate[Date] ) )"; m19.DisplayFolder = @"02 Target & Time"; }
m19.FormatString = @"#,##0";

// 02 Target & Time — Margin % LY
var m20 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Margin % LY");
if (m20 == null) { m20 = measuresTable.AddMeasure(@"Margin % LY", @"CALCULATE ( [Margin %], REMOVEFILTERS ( DimDate ),
    SAMEPERIODLASTYEAR ( DimDate[Date] ) )", @"02 Target & Time"); }
else { m20.Expression = @"CALCULATE ( [Margin %], REMOVEFILTERS ( DimDate ),
    SAMEPERIODLASTYEAR ( DimDate[Date] ) )"; m20.DisplayFolder = @"02 Target & Time"; }
m20.FormatString = @"0.0%";

// 02 Target & Time — vs LY %
var m21 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"vs LY %");
if (m21 == null) { m21 = measuresTable.AddMeasure(@"vs LY %", @"DIVIDE ( [Net Sales] - [Net Sales LY], [Net Sales LY] )", @"02 Target & Time"); }
else { m21.Expression = @"DIVIDE ( [Net Sales] - [Net Sales LY], [Net Sales LY] )"; m21.DisplayFolder = @"02 Target & Time"; }
m21.FormatString = @"0.0%";

// 02 Target & Time — Volume vs LY %
var m22 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Volume vs LY %");
if (m22 == null) { m22 = measuresTable.AddMeasure(@"Volume vs LY %", @"DIVIDE ( [Volume Cases] - [Volume Cases LY], [Volume Cases LY] )", @"02 Target & Time"); }
else { m22.Expression = @"DIVIDE ( [Volume Cases] - [Volume Cases LY], [Volume Cases LY] )"; m22.DisplayFolder = @"02 Target & Time"; }
m22.FormatString = @"0.0%";

// 02 Target & Time — Margin pp vs LY
var m23 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Margin pp vs LY");
if (m23 == null) { m23 = measuresTable.AddMeasure(@"Margin pp vs LY", @"[Margin %] - [Margin % LY]", @"02 Target & Time"); }
else { m23.Expression = @"[Margin %] - [Margin % LY]"; m23.DisplayFolder = @"02 Target & Time"; }
m23.FormatString = @"+0.0%;-0.0%";

// 02 Target & Time — Net Sales YTD
var m24 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Net Sales YTD");
if (m24 == null) { m24 = measuresTable.AddMeasure(@"Net Sales YTD", @"CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
    DATESYTD ( DimDate[Date] ) )", @"02 Target & Time"); }
else { m24.Expression = @"CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
    DATESYTD ( DimDate[Date] ) )"; m24.DisplayFolder = @"02 Target & Time"; }
m24.FormatString = @"#,##0";

// 02 Target & Time — Net Sales Rolling 3M
var m25 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Net Sales Rolling 3M");
if (m25 == null) { m25 = measuresTable.AddMeasure(@"Net Sales Rolling 3M", @"CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
    DATESINPERIOD ( DimDate[Date], MAX ( DimDate[Date] ), -3, MONTH ) )", @"02 Target & Time"); }
else { m25.Expression = @"CALCULATE ( [Net Sales], REMOVEFILTERS ( DimDate ),
    DATESINPERIOD ( DimDate[Date], MAX ( DimDate[Date] ), -3, MONTH ) )"; m25.DisplayFolder = @"02 Target & Time"; }
m25.FormatString = @"#,##0";

// 03 Price-Volume-Mix — Sales Change vs LY
var m26 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Sales Change vs LY");
if (m26 == null) { m26 = measuresTable.AddMeasure(@"Sales Change vs LY", @"[Net Sales] - [Net Sales LY]", @"03 Price-Volume-Mix"); }
else { m26.Expression = @"[Net Sales] - [Net Sales LY]"; m26.DisplayFolder = @"03 Price-Volume-Mix"; }
m26.FormatString = @"#,##0";

// 03 Price-Volume-Mix — Price Effect
var m27 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Price Effect");
if (m27 == null) { m27 = measuresTable.AddMeasure(@"Price Effect", @"SUMX (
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
)", @"03 Price-Volume-Mix"); }
else { m27.Expression = @"SUMX (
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
)"; m27.DisplayFolder = @"03 Price-Volume-Mix"; }
m27.FormatString = @"#,##0";

// 03 Price-Volume-Mix — Volume Effect
var m28 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Volume Effect");
if (m28 == null) { m28 = measuresTable.AddMeasure(@"Volume Effect", @"( [Volume Cases] - [Volume Cases LY] )
    * DIVIDE ( [Net Sales LY], [Volume Cases LY] )", @"03 Price-Volume-Mix"); }
else { m28.Expression = @"( [Volume Cases] - [Volume Cases LY] )
    * DIVIDE ( [Net Sales LY], [Volume Cases LY] )"; m28.DisplayFolder = @"03 Price-Volume-Mix"; }
m28.FormatString = @"#,##0";

// 03 Price-Volume-Mix — Mix Effect
var m29 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Mix Effect");
if (m29 == null) { m29 = measuresTable.AddMeasure(@"Mix Effect", @"[Sales Change vs LY] - [Price Effect] - [Volume Effect]", @"03 Price-Volume-Mix"); }
else { m29.Expression = @"[Sales Change vs LY] - [Price Effect] - [Volume Effect]"; m29.DisplayFolder = @"03 Price-Volume-Mix"; }
m29.FormatString = @"#,##0";

// 04 Distribution — Universe Outlets
var m30 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Universe Outlets");
if (m30 == null) { m30 = measuresTable.AddMeasure(@"Universe Outlets", @"CALCULATE ( COUNTROWS ( DimOutlet ), DimOutlet[IsUniverse] = 1 )", @"04 Distribution"); }
else { m30.Expression = @"CALCULATE ( COUNTROWS ( DimOutlet ), DimOutlet[IsUniverse] = 1 )"; m30.DisplayFolder = @"04 Distribution"; }
m30.FormatString = @"#,##0";

// 04 Distribution — Stocked Outlets
var m31 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Stocked Outlets");
if (m31 == null) { m31 = measuresTable.AddMeasure(@"Stocked Outlets", @"VAR LatestMonth = MAX ( FactDistribution[MonthStart] )
RETURN
    CALCULATE ( DISTINCTCOUNT ( FactDistribution[OutletKey] ),
        FactDistribution[IsStocked] = 1,
        FactDistribution[MonthStart] = LatestMonth )", @"04 Distribution"); }
else { m31.Expression = @"VAR LatestMonth = MAX ( FactDistribution[MonthStart] )
RETURN
    CALCULATE ( DISTINCTCOUNT ( FactDistribution[OutletKey] ),
        FactDistribution[IsStocked] = 1,
        FactDistribution[MonthStart] = LatestMonth )"; m31.DisplayFolder = @"04 Distribution"; }
m31.FormatString = @"#,##0";

// 04 Distribution — Numeric Distribution %
var m32 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Numeric Distribution %");
if (m32 == null) { m32 = measuresTable.AddMeasure(@"Numeric Distribution %", @"DIVIDE ( [Stocked Outlets], [Universe Outlets] )", @"04 Distribution"); }
else { m32.Expression = @"DIVIDE ( [Stocked Outlets], [Universe Outlets] )"; m32.DisplayFolder = @"04 Distribution"; }
m32.FormatString = @"0.0%";

// 04 Distribution — Universe Weight
var m33 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Universe Weight");
if (m33 == null) { m33 = measuresTable.AddMeasure(@"Universe Weight", @"CALCULATE ( SUM ( DimOutlet[SalesWeight] ), DimOutlet[IsUniverse] = 1 )", @"04 Distribution"); }
else { m33.Expression = @"CALCULATE ( SUM ( DimOutlet[SalesWeight] ), DimOutlet[IsUniverse] = 1 )"; m33.DisplayFolder = @"04 Distribution"; }
m33.FormatString = @"#,##0";

// 04 Distribution — Stocked Outlet Weight
var m34 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Stocked Outlet Weight");
if (m34 == null) { m34 = measuresTable.AddMeasure(@"Stocked Outlet Weight", @"VAR LatestMonth = MAX ( FactDistribution[MonthStart] )
RETURN
    CALCULATE (
        SUMX ( VALUES ( FactDistribution[OutletKey] ),
            LOOKUPVALUE ( DimOutlet[SalesWeight],
                DimOutlet[OutletKey], FactDistribution[OutletKey] ) ),
        FactDistribution[IsStocked] = 1,
        FactDistribution[MonthStart] = LatestMonth )", @"04 Distribution"); }
else { m34.Expression = @"VAR LatestMonth = MAX ( FactDistribution[MonthStart] )
RETURN
    CALCULATE (
        SUMX ( VALUES ( FactDistribution[OutletKey] ),
            LOOKUPVALUE ( DimOutlet[SalesWeight],
                DimOutlet[OutletKey], FactDistribution[OutletKey] ) ),
        FactDistribution[IsStocked] = 1,
        FactDistribution[MonthStart] = LatestMonth )"; m34.DisplayFolder = @"04 Distribution"; }
m34.FormatString = @"#,##0";

// 04 Distribution — Weighted Distribution %
var m35 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Weighted Distribution %");
if (m35 == null) { m35 = measuresTable.AddMeasure(@"Weighted Distribution %", @"DIVIDE ( [Stocked Outlet Weight], [Universe Weight] )", @"04 Distribution"); }
else { m35.Expression = @"DIVIDE ( [Stocked Outlet Weight], [Universe Weight] )"; m35.DisplayFolder = @"04 Distribution"; }
m35.FormatString = @"0.0%";

// 04 Distribution — Active Outlets
var m36 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Active Outlets");
if (m36 == null) { m36 = measuresTable.AddMeasure(@"Active Outlets", @"DISTINCTCOUNT ( FactSales[OutletKey] )", @"04 Distribution"); }
else { m36.Expression = @"DISTINCTCOUNT ( FactSales[OutletKey] )"; m36.DisplayFolder = @"04 Distribution"; }
m36.FormatString = @"#,##0";

// 04 Distribution — Active Outlet %
var m37 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Active Outlet %");
if (m37 == null) { m37 = measuresTable.AddMeasure(@"Active Outlet %", @"DIVIDE ( [Active Outlets], [Universe Outlets] )", @"04 Distribution"); }
else { m37.Expression = @"DIVIDE ( [Active Outlets], [Universe Outlets] )"; m37.DisplayFolder = @"04 Distribution"; }
m37.FormatString = @"0.0%";

// 04 Distribution — Out-of-Stock Outlets
var m38 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Out-of-Stock Outlets");
if (m38 == null) { m38 = measuresTable.AddMeasure(@"Out-of-Stock Outlets", @"VAR LatestMonth = MAX ( FactDistribution[MonthStart] )
RETURN
    CALCULATE ( DISTINCTCOUNT ( FactDistribution[OutletKey] ),
        FactDistribution[IsStocked] = 1,
        FactDistribution[IsOutOfStock] = 1,
        FactDistribution[MonthStart] = LatestMonth )", @"04 Distribution"); }
else { m38.Expression = @"VAR LatestMonth = MAX ( FactDistribution[MonthStart] )
RETURN
    CALCULATE ( DISTINCTCOUNT ( FactDistribution[OutletKey] ),
        FactDistribution[IsStocked] = 1,
        FactDistribution[IsOutOfStock] = 1,
        FactDistribution[MonthStart] = LatestMonth )"; m38.DisplayFolder = @"04 Distribution"; }
m38.FormatString = @"#,##0";

// 04 Distribution — Out-of-Stock %
var m39 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Out-of-Stock %");
if (m39 == null) { m39 = measuresTable.AddMeasure(@"Out-of-Stock %", @"DIVIDE ( [Out-of-Stock Outlets], [Stocked Outlets] )", @"04 Distribution"); }
else { m39.Expression = @"DIVIDE ( [Out-of-Stock Outlets], [Stocked Outlets] )"; m39.DisplayFolder = @"04 Distribution"; }
m39.FormatString = @"0.0%";

// 05 Promotion — Promo Net Sales
var m40 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Promo Net Sales");
if (m40 == null) { m40 = measuresTable.AddMeasure(@"Promo Net Sales", @"CALCULATE ( [Net Sales], FactSales[IsPromo] = TRUE () )", @"05 Promotion"); }
else { m40.Expression = @"CALCULATE ( [Net Sales], FactSales[IsPromo] = TRUE () )"; m40.DisplayFolder = @"05 Promotion"; }
m40.FormatString = @"#,##0";

// 05 Promotion — Non-Promo Net Sales
var m41 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Non-Promo Net Sales");
if (m41 == null) { m41 = measuresTable.AddMeasure(@"Non-Promo Net Sales", @"CALCULATE ( [Net Sales], FactSales[IsPromo] = FALSE () )", @"05 Promotion"); }
else { m41.Expression = @"CALCULATE ( [Net Sales], FactSales[IsPromo] = FALSE () )"; m41.DisplayFolder = @"05 Promotion"; }
m41.FormatString = @"#,##0";

// 05 Promotion — % Sales on Promo
var m42 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"% Sales on Promo");
if (m42 == null) { m42 = measuresTable.AddMeasure(@"% Sales on Promo", @"DIVIDE ( [Promo Net Sales], [Net Sales] )", @"05 Promotion"); }
else { m42.Expression = @"DIVIDE ( [Promo Net Sales], [Net Sales] )"; m42.DisplayFolder = @"05 Promotion"; }
m42.FormatString = @"0.0%";

// 05 Promotion — Promo Volume Cases
var m43 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Promo Volume Cases");
if (m43 == null) { m43 = measuresTable.AddMeasure(@"Promo Volume Cases", @"CALCULATE ( [Volume Cases], FactSales[IsPromo] = TRUE () )", @"05 Promotion"); }
else { m43.Expression = @"CALCULATE ( [Volume Cases], FactSales[IsPromo] = TRUE () )"; m43.DisplayFolder = @"05 Promotion"; }
m43.FormatString = @"#,##0";

// 05 Promotion — Non-Promo Volume Cases
var m44 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Non-Promo Volume Cases");
if (m44 == null) { m44 = measuresTable.AddMeasure(@"Non-Promo Volume Cases", @"CALCULATE ( [Volume Cases], FactSales[IsPromo] = FALSE () )", @"05 Promotion"); }
else { m44.Expression = @"CALCULATE ( [Volume Cases], FactSales[IsPromo] = FALSE () )"; m44.DisplayFolder = @"05 Promotion"; }
m44.FormatString = @"#,##0";

// 05 Promotion — Promo Margin %
var m45 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Promo Margin %");
if (m45 == null) { m45 = measuresTable.AddMeasure(@"Promo Margin %", @"CALCULATE ( [Margin %], FactSales[IsPromo] = TRUE () )", @"05 Promotion"); }
else { m45.Expression = @"CALCULATE ( [Margin %], FactSales[IsPromo] = TRUE () )"; m45.DisplayFolder = @"05 Promotion"; }
m45.FormatString = @"0.0%";

// 05 Promotion — Non-Promo Margin %
var m46 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Non-Promo Margin %");
if (m46 == null) { m46 = measuresTable.AddMeasure(@"Non-Promo Margin %", @"CALCULATE ( [Margin %], FactSales[IsPromo] = FALSE () )", @"05 Promotion"); }
else { m46.Expression = @"CALCULATE ( [Margin %], FactSales[IsPromo] = FALSE () )"; m46.DisplayFolder = @"05 Promotion"; }
m46.FormatString = @"0.0%";

// 05 Promotion — Margin Dilution pp
var m47 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Margin Dilution pp");
if (m47 == null) { m47 = measuresTable.AddMeasure(@"Margin Dilution pp", @"[Promo Margin %] - [Non-Promo Margin %]", @"05 Promotion"); }
else { m47.Expression = @"[Promo Margin %] - [Non-Promo Margin %]"; m47.DisplayFolder = @"05 Promotion"; }
m47.FormatString = @"+0.0%;-0.0%";

// 05 Promotion — Promo Discount %
var m48 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Promo Discount %");
if (m48 == null) { m48 = measuresTable.AddMeasure(@"Promo Discount %", @"CALCULATE ( [Discount %], FactSales[IsPromo] = TRUE () )", @"05 Promotion"); }
else { m48.Expression = @"CALCULATE ( [Discount %], FactSales[IsPromo] = TRUE () )"; m48.DisplayFolder = @"05 Promotion"; }
m48.FormatString = @"0.0%";

// 05 Promotion — Promo Spend (Discount)
var m49 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Promo Spend (Discount)");
if (m49 == null) { m49 = measuresTable.AddMeasure(@"Promo Spend (Discount)", @"CALCULATE ( [Discount Amount], FactSales[IsPromo] = TRUE () )", @"05 Promotion"); }
else { m49.Expression = @"CALCULATE ( [Discount Amount], FactSales[IsPromo] = TRUE () )"; m49.DisplayFolder = @"05 Promotion"; }
m49.FormatString = @"#,##0";

// 05 Promotion — Promo Active Days
var m50 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Promo Active Days");
if (m50 == null) { m50 = measuresTable.AddMeasure(@"Promo Active Days", @"CALCULATE ( DISTINCTCOUNT ( FactSales[Date] ), FactSales[IsPromo] = TRUE () )", @"05 Promotion"); }
else { m50.Expression = @"CALCULATE ( DISTINCTCOUNT ( FactSales[Date] ), FactSales[IsPromo] = TRUE () )"; m50.DisplayFolder = @"05 Promotion"; }
m50.FormatString = @"#,##0";

// 05 Promotion — Non-Promo Active Days
var m51 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Non-Promo Active Days");
if (m51 == null) { m51 = measuresTable.AddMeasure(@"Non-Promo Active Days", @"CALCULATE ( DISTINCTCOUNT ( FactSales[Date] ), FactSales[IsPromo] = FALSE () )", @"05 Promotion"); }
else { m51.Expression = @"CALCULATE ( DISTINCTCOUNT ( FactSales[Date] ), FactSales[IsPromo] = FALSE () )"; m51.DisplayFolder = @"05 Promotion"; }
m51.FormatString = @"#,##0";

// 05 Promotion — Promo Uplift % (est.)
var m52 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Promo Uplift % (est.)");
if (m52 == null) { m52 = measuresTable.AddMeasure(@"Promo Uplift % (est.)", @"VAR PromoDaily = DIVIDE ( [Promo Volume Cases], [Promo Active Days] )
VAR BaseDaily = DIVIDE ( [Non-Promo Volume Cases], [Non-Promo Active Days] )
RETURN DIVIDE ( PromoDaily - BaseDaily, BaseDaily )", @"05 Promotion"); }
else { m52.Expression = @"VAR PromoDaily = DIVIDE ( [Promo Volume Cases], [Promo Active Days] )
VAR BaseDaily = DIVIDE ( [Non-Promo Volume Cases], [Non-Promo Active Days] )
RETURN DIVIDE ( PromoDaily - BaseDaily, BaseDaily )"; m52.DisplayFolder = @"05 Promotion"; }
m52.FormatString = @"0.0%";

// 05 Promotion — Incremental Volume (est.)
var m53 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Incremental Volume (est.)");
if (m53 == null) { m53 = measuresTable.AddMeasure(@"Incremental Volume (est.)", @"VAR BaseDaily = DIVIDE ( [Non-Promo Volume Cases], [Non-Promo Active Days] )
RETURN [Promo Volume Cases] - BaseDaily * [Promo Active Days]", @"05 Promotion"); }
else { m53.Expression = @"VAR BaseDaily = DIVIDE ( [Non-Promo Volume Cases], [Non-Promo Active Days] )
RETURN [Promo Volume Cases] - BaseDaily * [Promo Active Days]"; m53.DisplayFolder = @"05 Promotion"; }
m53.FormatString = @"#,##0";

// 05 Promotion — Incremental Margin (est.)
var m54 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Incremental Margin (est.)");
if (m54 == null) { m54 = measuresTable.AddMeasure(@"Incremental Margin (est.)", @"VAR PromoMarginPerCase =
    DIVIDE ( CALCULATE ( [Gross Margin], FactSales[IsPromo] = TRUE () ),
             [Promo Volume Cases] )
RETURN [Incremental Volume (est.)] * PromoMarginPerCase", @"05 Promotion"); }
else { m54.Expression = @"VAR PromoMarginPerCase =
    DIVIDE ( CALCULATE ( [Gross Margin], FactSales[IsPromo] = TRUE () ),
             [Promo Volume Cases] )
RETURN [Incremental Volume (est.)] * PromoMarginPerCase"; m54.DisplayFolder = @"05 Promotion"; }
m54.FormatString = @"#,##0";

// 05 Promotion — Promo ROI (est.)
var m55 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Promo ROI (est.)");
if (m55 == null) { m55 = measuresTable.AddMeasure(@"Promo ROI (est.)", @"DIVIDE ( [Incremental Margin (est.)] - [Promo Spend (Discount)],
         [Promo Spend (Discount)] )", @"05 Promotion"); }
else { m55.Expression = @"DIVIDE ( [Incremental Margin (est.)] - [Promo Spend (Discount)],
         [Promo Spend (Discount)] )"; m55.DisplayFolder = @"05 Promotion"; }
m55.FormatString = @"#,##0";

// 06 Inventory — Stock Cases
var m56 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Stock Cases");
if (m56 == null) { m56 = measuresTable.AddMeasure(@"Stock Cases", @"VAR LatestSnapshot = MAX ( FactInventory[SnapshotDate] )
RETURN
    CALCULATE ( SUM ( FactInventory[StockCases] ),
        FactInventory[SnapshotDate] = LatestSnapshot )", @"06 Inventory"); }
else { m56.Expression = @"VAR LatestSnapshot = MAX ( FactInventory[SnapshotDate] )
RETURN
    CALCULATE ( SUM ( FactInventory[StockCases] ),
        FactInventory[SnapshotDate] = LatestSnapshot )"; m56.DisplayFolder = @"06 Inventory"; }
m56.FormatString = @"#,##0";

// 06 Inventory — Stock Value
var m57 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Stock Value");
if (m57 == null) { m57 = measuresTable.AddMeasure(@"Stock Value", @"VAR LatestSnapshot = MAX ( FactInventory[SnapshotDate] )
RETURN
    CALCULATE (
        SUMX ( FactInventory,
            FactInventory[StockCases] * RELATED ( DimProduct[UnitCost] ) ),
        FactInventory[SnapshotDate] = LatestSnapshot )", @"06 Inventory"); }
else { m57.Expression = @"VAR LatestSnapshot = MAX ( FactInventory[SnapshotDate] )
RETURN
    CALCULATE (
        SUMX ( FactInventory,
            FactInventory[StockCases] * RELATED ( DimProduct[UnitCost] ) ),
        FactInventory[SnapshotDate] = LatestSnapshot )"; m57.DisplayFolder = @"06 Inventory"; }
m57.FormatString = @"#,##0";

// 06 Inventory — Avg Daily Volume (L90D)
var m58 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Avg Daily Volume (L90D)");
if (m58 == null) { m58 = measuresTable.AddMeasure(@"Avg Daily Volume (L90D)", @"VAR EndDate = MAX ( DimDate[Date] )
RETURN
    DIVIDE (
        CALCULATE ( [Volume Cases], REMOVEFILTERS ( DimDate ),
            DATESBETWEEN ( DimDate[Date], EndDate - 89, EndDate ) ),
        90 )", @"06 Inventory"); }
else { m58.Expression = @"VAR EndDate = MAX ( DimDate[Date] )
RETURN
    DIVIDE (
        CALCULATE ( [Volume Cases], REMOVEFILTERS ( DimDate ),
            DATESBETWEEN ( DimDate[Date], EndDate - 89, EndDate ) ),
        90 )"; m58.DisplayFolder = @"06 Inventory"; }
m58.FormatString = @"#,##0";

// 06 Inventory — Days of Cover
var m59 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Days of Cover");
if (m59 == null) { m59 = measuresTable.AddMeasure(@"Days of Cover", @"DIVIDE ( [Stock Cases], [Avg Daily Volume (L90D)] )", @"06 Inventory"); }
else { m59.Expression = @"DIVIDE ( [Stock Cases], [Avg Daily Volume (L90D)] )"; m59.DisplayFolder = @"06 Inventory"; }
m59.FormatString = @"#,##0";

// 06 Inventory — Near Expiry Cases
var m60 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Near Expiry Cases");
if (m60 == null) { m60 = measuresTable.AddMeasure(@"Near Expiry Cases", @"VAR LatestSnapshot = MAX ( FactInventory[SnapshotDate] )
RETURN
    CALCULATE ( SUM ( FactInventory[StockCases] ),
        FactInventory[SnapshotDate] = LatestSnapshot,
        FactInventory[ExpiryDate] >= LatestSnapshot,
        FactInventory[ExpiryDate] <= LatestSnapshot + 60 )", @"06 Inventory"); }
else { m60.Expression = @"VAR LatestSnapshot = MAX ( FactInventory[SnapshotDate] )
RETURN
    CALCULATE ( SUM ( FactInventory[StockCases] ),
        FactInventory[SnapshotDate] = LatestSnapshot,
        FactInventory[ExpiryDate] >= LatestSnapshot,
        FactInventory[ExpiryDate] <= LatestSnapshot + 60 )"; m60.DisplayFolder = @"06 Inventory"; }
m60.FormatString = @"#,##0";

// 06 Inventory — Expiry Risk %
var m61 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Expiry Risk %");
if (m61 == null) { m61 = measuresTable.AddMeasure(@"Expiry Risk %", @"DIVIDE ( [Near Expiry Cases], [Stock Cases] )", @"06 Inventory"); }
else { m61.Expression = @"DIVIDE ( [Near Expiry Cases], [Stock Cases] )"; m61.DisplayFolder = @"06 Inventory"; }
m61.FormatString = @"0.0%";

// 06 Inventory — SKUs with Stock
var m62 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"SKUs with Stock");
if (m62 == null) { m62 = measuresTable.AddMeasure(@"SKUs with Stock", @"COUNTROWS ( FILTER ( VALUES ( DimProduct[SKUKey] ), [Stock Cases] > 0 ) )", @"06 Inventory"); }
else { m62.Expression = @"COUNTROWS ( FILTER ( VALUES ( DimProduct[SKUKey] ), [Stock Cases] > 0 ) )"; m62.DisplayFolder = @"06 Inventory"; }
m62.FormatString = @"#,##0";

// 06 Inventory — Slow Mover SKUs
var m63 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Slow Mover SKUs");
if (m63 == null) { m63 = measuresTable.AddMeasure(@"Slow Mover SKUs", @"COUNTROWS (
    FILTER ( VALUES ( DimProduct[SKUKey] ),
        VAR Stock = [Stock Cases]
        VAR Cover = [Days of Cover]
        RETURN Stock > 0 && ( ISBLANK ( Cover ) || Cover > 90 ) ) )", @"06 Inventory"); }
else { m63.Expression = @"COUNTROWS (
    FILTER ( VALUES ( DimProduct[SKUKey] ),
        VAR Stock = [Stock Cases]
        VAR Cover = [Days of Cover]
        RETURN Stock > 0 && ( ISBLANK ( Cover ) || Cover > 90 ) ) )"; m63.DisplayFolder = @"06 Inventory"; }
m63.FormatString = @"#,##0";

// 06 Inventory — Slow Mover %
var m64 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Slow Mover %");
if (m64 == null) { m64 = measuresTable.AddMeasure(@"Slow Mover %", @"DIVIDE ( [Slow Mover SKUs], [SKUs with Stock] )", @"06 Inventory"); }
else { m64.Expression = @"DIVIDE ( [Slow Mover SKUs], [SKUs with Stock] )"; m64.DisplayFolder = @"06 Inventory"; }
m64.FormatString = @"0.0%";

// 07 Ranking — Sales Share %
var m65 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Sales Share %");
if (m65 == null) { m65 = measuresTable.AddMeasure(@"Sales Share %", @"DIVIDE ( [Net Sales],
    CALCULATE ( [Net Sales], ALL ( DimProduct ), ALL ( DimCategory ) ) )", @"07 Ranking"); }
else { m65.Expression = @"DIVIDE ( [Net Sales],
    CALCULATE ( [Net Sales], ALL ( DimProduct ), ALL ( DimCategory ) ) )"; m65.DisplayFolder = @"07 Ranking"; }
m65.FormatString = @"0.0%";

// 07 Ranking — Share of Total Sales %
var m66 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Share of Total Sales %");
if (m66 == null) { m66 = measuresTable.AddMeasure(@"Share of Total Sales %", @"DIVIDE ( [Net Sales],
    CALCULATE ( [Net Sales], ALL ( DimRegion ), ALL ( DimOutlet ),
        ALL ( DimProduct ), ALL ( DimCategory ) ) )", @"07 Ranking"); }
else { m66.Expression = @"DIVIDE ( [Net Sales],
    CALCULATE ( [Net Sales], ALL ( DimRegion ), ALL ( DimOutlet ),
        ALL ( DimProduct ), ALL ( DimCategory ) ) )"; m66.DisplayFolder = @"07 Ranking"; }
m66.FormatString = @"0.0%";

// 07 Ranking — SKU Rank
var m67 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"SKU Rank");
if (m67 == null) { m67 = measuresTable.AddMeasure(@"SKU Rank", @"RANKX ( ALL ( DimProduct ), [Net Sales], , DESC, DENSE )", @"07 Ranking"); }
else { m67.Expression = @"RANKX ( ALL ( DimProduct ), [Net Sales], , DESC, DENSE )"; m67.DisplayFolder = @"07 Ranking"; }
m67.FormatString = @"#,##0";

// 07 Ranking — Cumulative Sales % (Pareto)
var m68 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Cumulative Sales % (Pareto)");
if (m68 == null) { m68 = measuresTable.AddMeasure(@"Cumulative Sales % (Pareto)", @"VAR CurrentSales = [Net Sales]
VAR AllSKUs =
    ADDCOLUMNS ( ALL ( DimProduct ), ""@Sales"", [Net Sales] )
RETURN
    DIVIDE (
        SUMX ( FILTER ( AllSKUs, [@Sales] >= CurrentSales ), [@Sales] ),
        SUMX ( AllSKUs, [@Sales] ) )", @"07 Ranking"); }
else { m68.Expression = @"VAR CurrentSales = [Net Sales]
VAR AllSKUs =
    ADDCOLUMNS ( ALL ( DimProduct ), ""@Sales"", [Net Sales] )
RETURN
    DIVIDE (
        SUMX ( FILTER ( AllSKUs, [@Sales] >= CurrentSales ), [@Sales] ),
        SUMX ( AllSKUs, [@Sales] ) )"; m68.DisplayFolder = @"07 Ranking"; }
m68.FormatString = @"0.0%";

// 07 Ranking — ABC Class
var m69 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"ABC Class");
if (m69 == null) { m69 = measuresTable.AddMeasure(@"ABC Class", @"VAR Cum = [Cumulative Sales % (Pareto)]
RETURN
    IF ( ISBLANK ( Cum ), BLANK (),
        IF ( Cum <= 0.80, ""A"", IF ( Cum <= 0.95, ""B"", ""C"" ) ) )", @"07 Ranking"); }
else { m69.Expression = @"VAR Cum = [Cumulative Sales % (Pareto)]
RETURN
    IF ( ISBLANK ( Cum ), BLANK (),
        IF ( Cum <= 0.80, ""A"", IF ( Cum <= 0.95, ""B"", ""C"" ) ) )"; m69.DisplayFolder = @"07 Ranking"; }

// 08 Alerts — Attainment Status
var m70 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Attainment Status");
if (m70 == null) { m70 = measuresTable.AddMeasure(@"Attainment Status", @"VAR a = [Attainment %]
RETURN
    IF ( ISBLANK ( a ), BLANK (),
        IF ( a >= 1, ""● على الهدف"",
            IF ( a >= 0.95, ""● قريب — متابعة"", ""● خطر — تدخل"" ) ) )", @"08 Alerts"); }
else { m70.Expression = @"VAR a = [Attainment %]
RETURN
    IF ( ISBLANK ( a ), BLANK (),
        IF ( a >= 1, ""● على الهدف"",
            IF ( a >= 0.95, ""● قريب — متابعة"", ""● خطر — تدخل"" ) ) )"; m70.DisplayFolder = @"08 Alerts"; }

// 08 Alerts — Attainment Color
var m71 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Attainment Color");
if (m71 == null) { m71 = measuresTable.AddMeasure(@"Attainment Color", @"VAR a = [Attainment %]
RETURN
    IF ( ISBLANK ( a ), ""#5C726B"",
        IF ( a >= 1, ""#0E7C66"",
            IF ( a >= 0.95, ""#D97706"", ""#C2410C"" ) ) )", @"08 Alerts"); }
else { m71.Expression = @"VAR a = [Attainment %]
RETURN
    IF ( ISBLANK ( a ), ""#5C726B"",
        IF ( a >= 1, ""#0E7C66"",
            IF ( a >= 0.95, ""#D97706"", ""#C2410C"" ) ) )"; m71.DisplayFolder = @"08 Alerts"; }

// 08 Alerts — vs LY Color
var m72 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"vs LY Color");
if (m72 == null) { m72 = measuresTable.AddMeasure(@"vs LY Color", @"IF ( ISBLANK ( [vs LY %] ), ""#5C726B"",
    IF ( [vs LY %] >= 0, ""#0E7C66"", ""#C2410C"" ) )", @"08 Alerts"); }
else { m72.Expression = @"IF ( ISBLANK ( [vs LY %] ), ""#5C726B"",
    IF ( [vs LY %] >= 0, ""#0E7C66"", ""#C2410C"" ) )"; m72.DisplayFolder = @"08 Alerts"; }

// 08 Alerts — OOS Status
var m73 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"OOS Status");
if (m73 == null) { m73 = measuresTable.AddMeasure(@"OOS Status", @"VAR o = [Out-of-Stock %]
RETURN
    IF ( ISBLANK ( o ), BLANK (),
        IF ( o <= 0.05, ""● سليم"",
            IF ( o <= 0.10, ""● متابعة"", ""● نفاد مرتفع"" ) ) )", @"08 Alerts"); }
else { m73.Expression = @"VAR o = [Out-of-Stock %]
RETURN
    IF ( ISBLANK ( o ), BLANK (),
        IF ( o <= 0.05, ""● سليم"",
            IF ( o <= 0.10, ""● متابعة"", ""● نفاد مرتفع"" ) ) )"; m73.DisplayFolder = @"08 Alerts"; }

// 08 Alerts — Days of Cover Status
var m74 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Days of Cover Status");
if (m74 == null) { m74 = measuresTable.AddMeasure(@"Days of Cover Status", @"VAR d = [Days of Cover]
RETURN
    IF ( ISBLANK ( d ), BLANK (),
        IF ( d < 14, ""● خطر نفاد"",
            IF ( d <= 60, ""● سليم"", ""● مخزون زائد"" ) ) )", @"08 Alerts"); }
else { m74.Expression = @"VAR d = [Days of Cover]
RETURN
    IF ( ISBLANK ( d ), BLANK (),
        IF ( d < 14, ""● خطر نفاد"",
            IF ( d <= 60, ""● سليم"", ""● مخزون زائد"" ) ) )"; m74.DisplayFolder = @"08 Alerts"; }

// 09 Visual Helpers — PVM Step Value
var m75 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"PVM Step Value");
if (m75 == null) { m75 = measuresTable.AddMeasure(@"PVM Step Value", @"SWITCH ( SELECTEDVALUE ( PVM_Steps[Step] ),
    ""LY"", [Net Sales LY],
    ""Volume"", [Volume Effect],
    ""Price"", [Price Effect],
    ""Mix"", [Mix Effect],
    ""Current"", [Net Sales] )", @"09 Visual Helpers"); }
else { m75.Expression = @"SWITCH ( SELECTEDVALUE ( PVM_Steps[Step] ),
    ""LY"", [Net Sales LY],
    ""Volume"", [Volume Effect],
    ""Price"", [Price Effect],
    ""Mix"", [Mix Effect],
    ""Current"", [Net Sales] )"; m75.DisplayFolder = @"09 Visual Helpers"; }
m75.FormatString = @"#,##0";

// 04 Distribution — corrected KPI-card measures (category average)
var m76 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Weighted Distribution % (Avg Category)");
if (m76 == null) { m76 = measuresTable.AddMeasure(@"Weighted Distribution % (Avg Category)", @"AVERAGEX ( VALUES ( DimCategory[CategoryKey] ), [Weighted Distribution %] )", @"04 Distribution"); }
else { m76.Expression = @"AVERAGEX ( VALUES ( DimCategory[CategoryKey] ), [Weighted Distribution %] )"; m76.DisplayFolder = @"04 Distribution"; }
m76.FormatString = @"0.0%";

var m77 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Numeric Distribution % (Avg Category)");
if (m77 == null) { m77 = measuresTable.AddMeasure(@"Numeric Distribution % (Avg Category)", @"AVERAGEX ( VALUES ( DimCategory[CategoryKey] ), [Numeric Distribution %] )", @"04 Distribution"); }
else { m77.Expression = @"AVERAGEX ( VALUES ( DimCategory[CategoryKey] ), [Numeric Distribution %] )"; m77.DisplayFolder = @"04 Distribution"; }
m77.FormatString = @"0.0%";

var m78 = measuresTable.Measures.FirstOrDefault(m => m.Name == @"Out-of-Stock % (Avg Category)");
if (m78 == null) { m78 = measuresTable.AddMeasure(@"Out-of-Stock % (Avg Category)", @"AVERAGEX ( VALUES ( DimCategory[CategoryKey] ), [Out-of-Stock %] )", @"04 Distribution"); }
else { m78.Expression = @"AVERAGEX ( VALUES ( DimCategory[CategoryKey] ), [Out-of-Stock %] )"; m78.DisplayFolder = @"04 Distribution"; }
m78.FormatString = @"0.0%";

Info("Done: 78 measures created/updated in _Measures.");