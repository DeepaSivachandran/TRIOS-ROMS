# Report Autocomplete Tamil Column Audit

**Branch:** `SP_31.5-Sathish`  
**Repository:** `D:\Sathish\TRIOS-ROMS`  
**Analysis type:** READ-ONLY  
**Source files modified:** None  
**Only file created:** `Report_Autocomplete_Tamil_Column_Audit.md`

---

## 1. Scope

This audit covers **only** the `MainForm -> Reports` menu tree (`tsmReports`, displayed text `&Reports`) and its submenu screens.

Explicitly excluded:

- Other Master menus outside `Reports`
- The separate sibling top-level menu `tsmSalesReports` / `S_Reports` and its screens
- Transaction/list screens outside the Report menu
- Commented-only grid references with no active designer control

Included:

- `Reports > Masters > ...`
- `Reports > PO & GRN > ...`
- `Reports > Purchase > ...`
- `Reports > Inventory/Stock Report > ...`
- `Reports > Finance > ...`
- `Reports > Purchase Tax > ...`
- `Reports > M Reports > ...`
- `Reports > S Reports > ...` — this is a submenu **under `Reports`**, not the separate `S_Reports` top-level menu

---

## 2. Menu and screen counts

| Metric | Count |
|---|---:|
| Descendant menu entries below `tsmReports` | 92 |
| Container/non-leaf menu entries | 8 |
| Leaf screens that open a form | 84 |
| Distinct Report form classes reached | 84 |
| Report screens with active Group/Subgroup/Brand autocomplete grids | 43 |
| Screen-entries with no form opened (empty/container handlers) | 2 root-level empty handlers plus 6 container nodes |

Notes:

- `tsmReports_Click` and `tsmMastersReport_Click` exist but are empty.
- Container nodes with no Click handler:
  `tsmZeroVsPo`, `tsmPurchaseReport`, `tsmInwardStockReport`,
  `tsmFinanceReport`, `tsmPurchaseTaxReports`, `tsmMSReports`,
  `tsmPurchaseHSNReport`.
- No two Report menu entries open the same form class.
- Some `menuCode` values are reused, so menu codes are not unique identifiers.

---

## 3. Key findings

1. **Default grid names are used consistently.** The active autocomplete grids are:
   - `DGV_FilterGroup`
   - `DGV_FilterSubgroup`
   - `DGV_FilterBrand`

2. **No alternative variable names were found** for these three semantic autocomplete grids in the Report menu scope. Names such as `dgvGroup`, `dgvSubGroup`, `dgvBrand`, and `groupGridView` were not found.

3. **Columns are not pre-defined in designers.** There is no designer `Columns.Add(...)`, no explicit `AutoGenerateColumns = true`, and no `DataPropertyName` for these grids. Columns are created implicitly when `objDs.Tables[0]` is assigned to `DataSource`.

4. **Tamil columns originate from the SQL result DataTable**, not from the C# request parameters. The list procedures accept English search text; the Tamil columns arrive in the returned DataTable.

5. **Every active qualifying grid explicitly references its Tamil column** after binding, for `HeaderText`, `Width`, Tamil font, `DisplayIndex`, or `Visible = false`.

6. **No active screen was found where the Tamil column is completely unreferenced in the form.** The only near-exception is `REPORT_PUR_ProductWiseLastPurchase`, where a `DGV_FilterBrand` control exists but is not populated or configured.

7. **No shared autocomplete setup helper exists.** Setup/filter/selection logic is duplicated per report form.

---

## 4. Legend used in the detailed table

| Symbol | Meaning |
|---|---|
| `G` | `DGV_FilterGroup`, Group autocomplete, Tamil column `PRG_TName` |
| `S` | `DGV_FilterSubgroup`, Subgroup autocomplete, Tamil column `PRSG_TName` |
| `B` | `DGV_FilterBrand`, Brand autocomplete, Tamil column `BD_TName` |
| `service@line` | `SPDataService` call line in the report `.cs` file |
| `bind@line` | `DGV_*.DataSource = objDs.Tables[0]` line |
| `ID@line` | ID column hidden at this line |
| `T@line` | Tamil column configured/hidden at this line |
| `DI@line` | `DisplayIndex` configured at this line |
| `designer@line` | Grid declared/hidden in `.designer.cs` |
| `show commented@line` | Grid show/BringToFront line is commented out |

Shared service definitions:

| Grid | Service method | Definition | Stored procedure |
|---|---|---|---|
| G | `udfnGroupList` | `ROMS/Service Class/SPDataService.cs:1494-1523` | `[MRG_ProductGroup]` at line 1500 |
| S | `udfnSubGroupList` | `ROMS/Service Class/SPDataService.cs:1572-1608` | `[MRG_ProductSubGroup]` at line 1578 |
| B | `udfnBrandList` | `ROMS/Service Class/SPDataService.cs:1926-1957` | `[MRG_Brand]` at line 1932 |

Stored procedure bodies are not present in this repository. Column names are proven from C# DataTable bindings and column lookups.

---

## 5. Detailed audit table

All paths are relative to repository root.

| S.No | Report Menu | Submenu | Form/Class Name | GridView Variable Name | Autocomplete Type | Tamil Column Name | Column Creation Location | Visibility Configuration Location |
|---:|---|---|---|---|---|---|---|---|
| 1 | Reports | Masters > Assigned Products | `REPORT_Assigned_Products`<br>`ROMS/REPORT_Assigned_Products.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@397 -> bind@406, dynamic from DataTable<br>S: service@583 -> bind@592, dynamic from DataTable<br>B: service@984 -> bind@993, dynamic from DataTable | G: designer@279; ID@407; T@409,411,413<br>S: designer@243; ID@593; T@595,597,599<br>B: designer@207; ID@994; DI@1000; T@996,998,1000-1001 |
| 2 | Reports | Inventory/Stock Report > Batchwise Stock Taking | `REPORT_Batchwise_Stock_Taking`<br>`ROMS/REPORT_Batchwise_Stock_Taking.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@474 -> bind@483<br>S: service@658 -> bind@667<br>B: service@815 -> bind@824 | G: designer@349; ID@484; T@486,488,490<br>S: designer@305; ID@668; T@670,672,674<br>B: designer@261; ID@825; DI@831; T@827,829,831-832 |
| 3 | Reports | Masters > Brand | `REPORT_CP_Brand`<br>`ROMS/REPORT_CP_Brand.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@1104 -> bind@1113<br>S: service@873 -> bind@882<br>B: service@1349 -> bind@1358 | G: designer@247; ID@1114; T@1116,1118,1120<br>S: designer@203; ID@883; T@885,887,889<br>B: designer@291; ID@1359; DI@1365; T@1361,1363,1365-1366 |
| 4 | Reports | Masters > Inactive Product | `REPORT_CP_InactiveProduct`<br>`ROMS/REPORT_CP_InactiveProduct.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@403 -> bind@412<br>S: service@591 -> bind@600 | G: designer@362; ID@413; T@415,417,419<br>S: designer@318; ID@601; T@603,605,607 |
| 5 | Reports | Masters > Product | `REPORT_CP_Product`<br>`ROMS/REPORT_CP_Product.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@2036 -> bind@2045<br>S: service@1796 -> bind@1805 | G: designer@344; ID@2046; T@2048,2050,2052<br>S: designer@300; ID@1806; T@1808,1810,1812 |
| 6 | Reports | Masters > Product Category | `REPORT_CP_Product_Category`<br>`ROMS/REPORT_CP_Product_Category.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@427 -> bind@436<br>S: service@613 -> bind@622<br>B: service@772 -> bind@781 | G: designer@354; ID@437; T@439,441,443<br>S: designer@310; ID@623; T@625,627,629<br>B: designer@266; ID@782; DI@788; T@784,786,788-789 |
| 7 | Reports | Masters > Product Rate & Offset | `REPORT_CP_Product_Rate`<br>`ROMS/REPORT_CP_Product_Rate.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@507 -> bind@516<br>S: service@694 -> bind@703<br>B: service@885 -> bind@894 | G: designer@322; ID@517; T@519,521,523<br>S: designer@286; ID@704; T@706,708,710<br>B: designer@250; ID@895; DI@901; T@897,899,901-902 |
| 8 | Reports | Masters > Product Rate Category | `REPORT_CP_Product_RC`<br>`ROMS/REPORT_CP_Product_RC.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@213 -> bind@222<br>S: service@578 -> bind@587<br>B: service@641 -> bind@650 | G: designer@334; ID@223; T@225,227,229<br>S: designer@378; ID@588; T@590,592,594<br>B: designer@290; ID@651; DI@657; T@653,655,657-658 |
| 9 | Reports | Masters > Product Subgroup | `REPORT_CP_Product_Subgroup`<br>`ROMS/REPORT_CP_Product_Subgroup.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@1107 -> bind@1116<br>S: service@865 -> bind@874<br>B: service@1358 -> bind@1367 | G: designer@247; ID@1117; T@1119,1121,1123<br>S: designer@203; ID@875; T@877,879,881<br>B: designer@291; ID@1368; DI@1374; T@1370,1372,1374-1375 |
| 10 | Reports | Inventory/Stock Report > Product Weight | `REPORT_CP_Product_Weight`<br>`ROMS/REPORT_CP_Product_Weight.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@441 -> bind@450<br>S: service@624 -> bind@633<br>B: service@782 -> bind@791 | G: designer@334; ID@451; T@453,455,457<br>S: designer@290; ID@634; T@636,638,640<br>B: designer@246; ID@792; DI@798; T@794,796,798-799 |
| 11 | Reports | Masters > Product Count | `REPORT_CP_ProductCount`<br>`ROMS/REPORT_CP_ProductCount.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@743 -> bind@752<br>S: service@930 -> bind@939<br>B: service@1121 -> bind@1130 | G: designer@280; ID@753; T@755,757,759<br>S: designer@244; ID@940; T@942,944,946<br>B: designer@352; ID@1131; DI@1137; T@1133,1135,1137-1138 |
| 12 | Reports | Purchase > Rate Change | `REPORT_CP_RateChange`<br>`ROMS/REPORT_CP_RateChange.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@826 -> bind@835<br>S: service@596 -> bind@605<br>B: service@1070 -> bind@1079 | G: designer@296; ID@836; T@838,840,842<br>S: designer@252; ID@606; T@608,610,612<br>B: designer@350; ID@1080; DI@1086; T@1082,1084,1086-1087 |
| 13 | Reports | Masters > Stock Location | `REPORT_CP_StockLocation`<br>`ROMS/REPORT_CP_StockLocation.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@2130 -> bind@2139<br>S: service@2196 -> bind@2205 | G: designer@346; ID@2140; T@2142,2144,2146<br>S: designer@258; ID@2206; T@2208,2210,2212 |
| 14 | Reports | M Reports > Entry Report | `REPORT_EntryReport`<br>`ROMS/REPORT_EntryReport.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@256 -> bind@264<br>S: service@326 -> bind@330<br>B: service@290 -> bind@299 | G: designer@824; ID@265; T@267,270-272; **Tamil hidden@268**; show commented@538<br>S: designer@736; ID@331; T@333,336-338; **Tamil hidden@334**; show commented@828<br>B: designer@691; ID@300; DI@307; T@302,305-308; **Tamil hidden@303**; show commented@1008 |
| 15 | Reports | PO & GRN > GRN Batch Detail | `REPORT_GRN_Batch_Detail`<br>`ROMS/REPORT_GRN_Batch_Detail.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@488 -> bind@497<br>S: service@671 -> bind@680 | G: designer@351; ID@498; T@500,502,504<br>S: designer@307; ID@681; T@683,685,687 |
| 16 | Reports | PO & GRN > GRN Supplier Detail | `REPORT_GRN_Supplier_Detail`<br>`ROMS/REPORT_GRN_Supplier_Detail.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@542 -> bind@551<br>S: service@726 -> bind@735 | G: designer@415; ID@552; T@554,556,558<br>S: designer@371; ID@736; T@738,740,742 |
| 17 | Reports | Purchase Tax > HSN > Purchase Hsn Name Wise Product | `REPORT_HSN_NameWise_Product`<br>`ROMS/REPORT_HSN_NameWise_Product.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@1143 -> bind@1152<br>S: service@1378 -> bind@1387 | G: designer@313; ID@1153; T@1155,1157,1159<br>S: designer@269; ID@1388; T@1390,1392,1394 |
| 18 | Reports | M Reports > M. Value Report | `REPORT_MValueReport`<br>`ROMS/REPORT_MValueReport.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@263 -> bind@271<br>S: service@297 -> bind@301<br>B: service@325 -> bind@334 | G: designer@1037; ID@272; T@274,277-279; **Tamil hidden@275**; show commented@547<br>S: designer@993; ID@302; T@304,307-309; **Tamil hidden@305**<br>B: designer@949; ID@335; DI@342; T@337,340-343; **Tamil hidden@338**; show commented@971 |
| 19 | Reports | Purchase > Price List | `REPORT_PriceList`<br>`ROMS/REPORT_PriceList.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@977 -> bind@986<br>S: service@1164 -> bind@1173<br>B: service@1355 -> bind@1364 | G: designer@386; ID@987; T@989,991,993<br>S: designer@342; ID@1174; T@1176,1178,1180<br>B: designer@298; ID@1365; DI@1371; T@1367,1369,1371-1372 |
| 20 | Reports | PO & GRN > PO Status Wise | `REPORT_ProductWise_Po`<br>`ROMS/REPORT_ProductWise_Po.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@446 -> bind@455<br>S: service@630 -> bind@639 | G: designer@315; ID@456; T@458,460,462<br>S: designer@271; ID@640; T@642,644,646 |
| 21 | Reports | Masters > Supplier wise Blocked Products | `REPORT_Pur_PO_Blocked_Products`<br>`ROMS/REPORT_Pur_PO_Blocked_Products.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@846 -> bind@855<br>S: service@1033 -> bind@1042 | G: designer@326; ID@856; T@858,860,862<br>S: designer@282; ID@1043; T@1045,1047,1049 |
| 22 | Reports | Purchase > Purchase Consolidated | `REPORT_PUR_Product_Consolidated`<br>`ROMS/REPORT_PUR_Product_Consolidated.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@567 -> bind@576<br>S: service@751 -> bind@760<br>B: service@908 -> bind@917 | G: designer@303; ID@577; T@579,581,583<br>S: designer@259; ID@761; T@763,765,767<br>B: designer@215; ID@918; DI@924; T@920,922,924-925 |
| 23 | Reports | Purchase > Purchase Productwise Batch | `REPORT_PUR_Productwise_Batch`<br>`ROMS/REPORT_PUR_Productwise_Batch.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@451 -> bind@460<br>S: service@635 -> bind@644<br>B: service@792 -> bind@801 | G: designer@393; ID@461; T@463,465,467<br>S: designer@349; ID@645; T@647,649,651<br>B: designer@305; ID@802; DI@808; T@804,806,808-809 |
| 24 | Reports | Purchase > Product Wise Last Purchased | `REPORT_PUR_ProductWiseLastPurchase`<br>`ROMS/REPORT_PUR_ProductWiseLastPurchase.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@418 -> bind@427<br>S: service@602 -> bind@611 | G: designer@427; ID@428; T@430,432,434<br>S: designer@383; ID@612; T@614,616,618<br>See ambiguity note: brand grid declared but inactive |
| 25 | Reports | Purchase > Purchase Product Wise | `REPORT_PUR_ProductWiseSummaryDetails`<br>`ROMS/REPORT_PUR_ProductWiseSummaryDetails.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@460 -> bind@469<br>S: service@646 -> bind@655<br>B: service@1051 -> bind@1060 | G: designer@361; ID@470; T@472,474,476<br>S: designer@317; ID@656; T@658,660,662<br>B: designer@273; ID@1061; DI@1067; T@1063,1065,1067-1068 |
| 26 | Reports | PO & GRN > PO Product Wise | `REPORT_PUR_PurchaseOrder`<br>`ROMS/REPORT_PUR_PurchaseOrder.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@746 -> bind@755<br>S: service@521 -> bind@530 | G: designer@341; ID@756; T@758,760,762<br>S: designer@297; ID@531; T@533,535,537 |
| 27 | Reports | Reports > S Reports > S Reports | `REPORT_S_EntryReport`<br>`ROMS/REPORT_S_EntryReport.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@261 -> bind@269<br>S: service@331 -> bind@335<br>B: service@295 -> bind@304 | G: designer@939; ID@270; T@272,275-277; **Tamil hidden@273**; show commented@544<br>S: designer@895; ID@336; T@338,341-343; **Tamil hidden@339**; show commented@834<br>B: designer@851; ID@305; DI@312; T@307,310-313; **Tamil hidden@308**; show commented@1014 |
| 28 | Reports | Inventory/Stock Report > As On Stock | `REPORT_Stock`<br>`ROMS/REPORT_Stock.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@1775 -> bind@1784<br>S: service@1309 -> bind@1318<br>B: service@1384 -> bind@1393 | G: designer@366; ID@1785; T@1787,1789,1791<br>S: designer@410; ID@1319; T@1321,1323,1325<br>B: designer@234; ID@1394; DI@1400; T@1396,1398,1400-1401 |
| 29 | Reports | Inventory/Stock Report > Stock Adjustment | `REPORT_Stock_Adjustment`<br>`ROMS/REPORT_Stock_Adjustment.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@523 -> bind@532<br>S: service@707 -> bind@716<br>B: service@1498 -> bind@1507 | G: designer@281; ID@533; T@535,537,539<br>S: designer@237; ID@717; T@719,721,723<br>B: designer@193; ID@1508; DI@1514; T@1510,1512,1514-1515 |
| 30 | Reports | Inventory/Stock Report > Stock Aging | `REPORT_Stock_Aging`<br>`ROMS/REPORT_Stock_Aging.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@1046 -> bind@1055<br>S: service@1254 -> bind@1263<br>B: service@1548 -> bind@1557 | G: designer@288; ID@1056; T@1058,1060,1062<br>S: designer@244; ID@1264; T@1266,1268,1270<br>B: designer@200; ID@1558; DI@1564; T@1560,1562,1564-1565 |
| 31 | Reports | Inventory/Stock Report > Stock Conversion | `REPORT_Stock_Conversion`<br>`ROMS/REPORT_Stock_Conversion.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@533 -> bind@542<br>S: service@717 -> bind@726<br>B: service@1464 -> bind@1473 | G: designer@334; ID@543; T@545,547,549<br>S: designer@290; ID@727; T@729,731,733<br>B: designer@246; ID@1474; DI@1480; T@1476,1478,1480-1481 |
| 32 | Reports | Inventory/Stock Report > Stock | `REPORT_Stock_Details`<br>`ROMS/REPORT_Stock_Details.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@578 -> bind@587<br>S: service@762 -> bind@771<br>B: service@1509 -> bind@1518 | G: designer@316; ID@588; T@590,592,594; duplicate handler wiring@912,913<br>S: designer@272; ID@772; T@774,776,778; duplicate handler wiring@956,957<br>B: designer@228; ID@1519; DI@1525; T@1521,1523,1525-1526; duplicate handler wiring@992,993 |
| 33 | Reports | Inventory/Stock Report > Stock Inward | `REPORT_Stock_Inward`<br>`ROMS/REPORT_Stock_Inward.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@622 -> bind@631<br>S: service@806 -> bind@815 | G: designer@419; ID@632; T@634,636,638<br>S: designer@375; ID@816; T@818,820,822 |
| 34 | Reports | Inventory/Stock Report > Stock Journal | `REPORT_Stock_Journal`<br>`ROMS/REPORT_Stock_Journal.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@523 -> bind@532<br>S: service@707 -> bind@716<br>B: service@1498 -> bind@1507 | G: designer@281; ID@533; T@535,537,539<br>S: designer@237; ID@717; T@719,721,723<br>B: designer@193; ID@1508; DI@1514; T@1510,1512,1514-1515 |
| 35 | Reports | Inventory/Stock Report > Non-Moving Product Stock | `REPORT_Stock_Non_Moving_Products`<br>`ROMS/REPORT_Stock_Non_Moving_Products.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@387 -> bind@396<br>S: service@571 -> bind@580<br>B: service@1473 -> bind@1482 | G: designer@345; ID@397; T@399,401,403<br>S: designer@301; ID@581; T@583,585,587<br>B: designer@245; ID@1483; DI@1489; T@1485,1487,1489-1490 |
| 36 | Reports | Inventory/Stock Report > Stock Outward | `REPORT_Stock_Outward`<br>`ROMS/REPORT_Stock_Outward.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@573 -> bind@582<br>S: service@757 -> bind@766 | G: designer@268; ID@583; T@585,587,589<br>S: designer@224; ID@767; T@769,771,773 |
| 37 | Reports | Inventory/Stock Report > Stock Taking | `REPORT_Stock_Taking`<br>`ROMS/REPORT_Stock_Taking.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@479 -> bind@488<br>S: service@663 -> bind@672<br>B: service@820 -> bind@829 | G: designer@351; ID@489; T@491,493,495<br>S: designer@307; ID@673; T@675,677,679<br>B: designer@263; ID@830; DI@836; T@832,834,836-837 |
| 38 | Reports | Inventory/Stock Report > Stock Valuation Summary | `REPORT_Stock_Valuation_DateWise`<br>`ROMS/REPORT_Stock_Valuation_DateWise.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@592 -> bind@601<br>S: service@800 -> bind@809 | G: designer@228; ID@602; T@604,606,608<br>S: designer@184; ID@810; T@812,814,816 |
| 39 | Reports | Masters > Supplier wise Products | `REPORT_SupplierWiseProduct`<br>`ROMS/REPORT_SupplierWiseProduct.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@943 -> bind@952<br>S: service@1131 -> bind@1140<br>B: service@1322 -> bind@1331 | G: designer@296; ID@953; T@955,957,959<br>S: designer@260; ID@1141; T@1143,1145,1147<br>B: designer@224; ID@1332; DI@1338; T@1334,1336,1338-1339 |
| 40 | Reports | Masters > Tax Changes | `REPORT_Tax_Changes`<br>`ROMS/REPORT_Tax_Changes.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup` | Group<br>Subgroup | `PRG_TName`<br>`PRSG_TName` | G: service@404 -> bind@413<br>S: service@588 -> bind@597 | G: designer@264; ID@414; T@416,418,420<br>S: designer@228; ID@598; T@600,602,604 |
| 41 | Reports | Masters > Unassigned Products | `REPORT_Unassigned_Products`<br>`ROMS/REPORT_Unassigned_Products.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@703 -> bind@712<br>S: service@473 -> bind@482<br>B: service@932 -> bind@941 | G: designer@289; ID@713; T@715,717,719<br>S: designer@245; ID@483; T@485,487,489<br>B: designer@201; ID@942; DI@948; T@944,946,948-949 |
| 42 | Reports | Masters > Zero Rate | `REPORT_ZeroRate`<br>`ROMS/REPORT_ZeroRate.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@925 -> bind@934<br>S: service@1113 -> bind@1122<br>B: service@1304 -> bind@1313 | G: designer@378; ID@935; T@937,939,941<br>S: designer@342; ID@1123; T@1125,1127,1129<br>B: designer@296; ID@1314; DI@1320; T@1316,1318,1320-1321 |
| 43 | Reports | PO & GRN > Zero Vs PO | `REPORT_ZeroVsPOGenerated`<br>`ROMS/REPORT_ZeroVsPOGenerated.cs` | G: `DGV_FilterGroup`<br>S: `DGV_FilterSubgroup`<br>B: `DGV_FilterBrand` | Group<br>Subgroup<br>Brand | `PRG_TName`<br>`PRSG_TName`<br>`BD_TName` | G: service@944 -> bind@953<br>S: service@1131 -> bind@1140<br>B: service@1329 -> bind@1338 | G: designer@327; ID@954; T@956,958,960<br>S: designer@291; ID@1141; T@1143,1145,1147<br>B: designer@255; ID@1339; DI@1345; T@1341,1343,1345-1346 |

---

## 6. Requested totals

| Metric | Count |
|---|---:|
| Total Report submenu screens | 84 |
| Total screens using Group autocomplete | 43 |
| Total screens using Subgroup autocomplete | 43 |
| Total screens using Brand autocomplete (active population) | 29 |
| Screens with declared but inactive Brand grid | 1 (`REPORT_PUR_ProductWiseLastPurchase`) |
| Screens using multiple autocomplete grids | 43 |
| Screens using all three active grids (G + S + B) | 29 |
| Screens using two active grids (G + S) | 14 |
| Active grid instances audited | 115 |
| Screens where Tamil columns are generated dynamically | 43 |
| Grid instances where Tamil columns are generated dynamically | 115 |
| Screens where active Tamil column is not explicitly referenced in the form | 0 |

### Screens using only Group + Subgroup (no active Brand)

1. `REPORT_CP_InactiveProduct`
2. `REPORT_CP_Product`
3. `REPORT_CP_StockLocation`
4. `REPORT_GRN_Batch_Detail`
5. `REPORT_GRN_Supplier_Detail`
6. `REPORT_HSN_NameWise_Product`
7. `REPORT_ProductWise_Po`
8. `REPORT_Pur_PO_Blocked_Products`
9. `REPORT_PUR_ProductWiseLastPurchase`
10. `REPORT_PUR_PurchaseOrder`
11. `REPORT_Stock_Inward`
12. `REPORT_Stock_Outward`
13. `REPORT_Stock_Valuation_DateWise`
14. `REPORT_Tax_Changes`

---

## 7. Dynamic Tamil column generation

All qualifying grids follow this pattern:

```text
SPDataService.udfnGroupList / udfnSubGroupList / udfnBrandList
  -> SqlDataAdapter.Fill(DataSet)
  -> objDs.Tables[0]
  -> DGV_Filter*.DataSource = objDs.Tables[0]
  -> DataGridView auto-generates columns from DataTable schema
  -> form configures PRG_TName / PRSG_TName / BD_TName by name
```

Evidence:

- No `Columns.Add(...)` for `DGV_FilterGroup`, `DGV_FilterSubgroup`, or `DGV_FilterBrand`.
- No `AutoGenerateColumns = true` literal found; WinForms default auto-generation applies when a DataTable is bound to a grid with no pre-defined columns.
- No `DataPropertyName` for these grids in designer files.
- No Tamil-column model mapping found in `ROMS/Model`.
- Stored procedure bodies are outside the repository, so the Tamil columns are proven only through the DataTables and column lookups in the forms.

---

## 8. Tamil columns explicitly hidden or legacy-styled

These three reports load the Tamil columns but explicitly hide them:

| Form | Grid(s) with Tamil hidden | Evidence |
|---|---|---|
| `REPORT_EntryReport` | G, S, B | `REPORT_EntryReport.cs:268`, `:334`, `:303` |
| `REPORT_MValueReport` | G, S, B | `REPORT_MValueReport.cs:275`, `:305`, `:338` |
| `REPORT_S_EntryReport` | G, S, B | `REPORT_S_EntryReport.cs:273`, `:339`, `:308` |

These same three reports retain commented-out legacy Tamil setup blocks and have grid-show lines commented out. They are still counted because data is actively loaded into the grids and the Tamil columns are actively referenced (hidden/configured).

---

## 9. Shared methods affecting multiple screens

### 9.1 Shared service methods

| Method | File | Effect | Report screen impact |
|---|---|---|---|
| `udfnGroupList` | `ROMS/Service Class/SPDataService.cs:1494-1523` | Calls `[MRG_ProductGroup]` and fills a DataSet used by Group autocomplete grids | All 43 Group grids |
| `udfnSubGroupList` | `ROMS/Service Class/SPDataService.cs:1572-1608` | Calls `[MRG_ProductSubGroup]` and fills a DataSet used by Subgroup autocomplete grids | All 43 Subgroup grids |
| `udfnBrandList` | `ROMS/Service Class/SPDataService.cs:1926-1957` | Calls `[MRG_Brand]` and fills a DataSet used by Brand autocomplete grids | All 29 active Brand grids |

Notes:

- These methods do **not** accept Tamil search parameters.
- The Tamil columns are returned by the stored procedures and consumed after binding.
- Common active ViewTypes:
  - Group: `7` in modern forms, `13` in the three legacy filter-style reports
  - Subgroup: `9` in modern forms, `18` in the three legacy filter-style reports
  - Brand: `6` in modern forms, `14` in the three legacy filter-style reports

### 9.2 Shared grid helper

| Method | File | Effect | Tamil impact |
|---|---|---|---|
| `ScrollToMatchingRow(this DataGridView dgv, string columnName, string searchText)` | `ROMS/Service Class/DataGridViewFilter.cs:12` | Case-insensitive `StartsWith` scroll/filter helper | No Tamil column hardcoded; report call sites use English columns |

Confirmed report call sites:

| Form | Call | Line |
|---|---|---:|
| `REPORT_EntryReport` | `DGV_FilterGroup.ScrollToMatchingRow("PRG_EName", txtGroup.Text)` | 525 |
| `REPORT_EntryReport` | `DGV_FilterSubgroup.ScrollToMatchingRow("PRSG_EName", txtSubGroup.Text)` | 811 |
| `REPORT_EntryReport` | `DGV_FilterBrand.ScrollToMatchingRow("BD_EName", txtBrand.Text)` | 995 |
| `REPORT_MValueReport` | Group / Subgroup / Brand English-column calls | 533 / 823 / 957 |
| `REPORT_S_EntryReport` | Group / Subgroup / Brand English-column calls | 530 / 816 / 1000 |

### 9.3 Generic helpers with no Tamil autocomplete role

| Helper | File | Finding |
|---|---|---|
| `DataBind.BindComboBoxListSelected` | `ROMS/Service Class/DataBind.cs:14` | Generic ComboBox binding; not used for these Tamil grids |
| `DataBind.BindCheckedListBox` | `ROMS/Service Class/DataBind.cs:33` | Generic CheckedListBox binding; not used for these Tamil grids |
| `DataService.FillDataSetSelectedField` | `ROMS/Service Class/DataService.cs:135` | Builds raw SQL for dropdown binding; not Group/Subgroup/Brand autocomplete data |
| `DataService.udfnGridSearchFilter` | `ROMS/Service Class/DataService.cs:163` | No `REPORT_*` call sites for these grids |
| `DataService.udfnreportGridSearchFilter` | `ROMS/Service Class/DataService.cs:240` | No `REPORT_*` call sites for these grids |

### 9.4 Report-local duplicated methods

These are not shared helpers; they are duplicated in each report form:

- `udfnGroupAutocomplete`
- `udfnSubGroupAutocomplete`
- `udfnBrandAutocomplete`
- Legacy variants: `udfnGroupFilter`, `udfnSubgroupFilter`, `udfnBrandFilter`

They generally read IDs and English names from the selected row, set the textbox value, store the ID in a label, and move focus. They do not use Tamil columns for selection.

---

## 10. Ambiguities and exclusions

### Excluded from the main table

| Screen | Reason |
|---|---|
| `REPORT_ItemMovementAnalysis` | `DGV_FilterGroup` exists and is bound at `REPORT_ItemMovementAnalysis.cs:939`, but the data comes from `udfnRackList` and columns are `RKID`, `RK_Description`, `RK_ShortName`, `RK_Name`. This is **rack** autocomplete, not product Group autocomplete. |
| `REPORT_SALES_NonMovingProduct` | Belongs to the separate top-level `S_Reports` menu, not `Reports`. |
| `REPORT_SALES_ProductWise` | Belongs to the separate top-level `S_Reports` menu, not `Reports`. |
| `REPORT_CardPayment` | Only commented-out grid references; no active designer control. |
| `REPORT_SALES_CardPayment` | Only commented-out grid references; no active designer control. |
| `REPORT_SALES_Scheme` | Only commented-out grid references; no active designer control. |
| `INV_StockRequest` | Only commented-out grid references; outside Report menu. |

### Important ambiguity

`REPORT_PUR_ProductWiseLastPurchase` declares `DGV_FilterBrand` in its designer and has brand handlers, but no active `udfnBrandList` call, no active `DataSource` assignment, and no `BD_TName` configuration. It is therefore **not counted** as a Brand autocomplete screen.

### Non-Report screens found with the same pattern

The following non-Report screens use the same Group/Subgroup/Brand autocomplete pattern but are excluded by scope:

- `CP_Bulk_Image_Update`
- `CP_BulkUpdate_Minqty`
- `CP_BulkUpdate_Offset_Value`
- `CP_BulkUpdate_RateCategory`
- `CP_HSNBulkUpdate`
- `CP_Product_Popup`
- `CP_ProductList`
- `CP_Rate_Change_Confirmation`
- `CP_Rate_ChangeApproval`
- `CP_Rate_ChangeList`
- `INV_Reconciliation`
- `MAR_Entry`
- `SAL_Entry`

Variant grids such as `grdGroup`, `grdSubGroup`, `grdBrand`, `grdGroupList`, `grdSubGroupList`, and `DGV_FilterRackgroup` are normal master/list or other-entity grids and were excluded after semantic tracing.

---

## 11. Read-only confirmation

- Current branch verified: `SP_31.5-Sathish`
- Working tree was clean before analysis.
- No source file was modified.
- No DataGridView property was changed.
- No file was deleted or renamed.
- This Markdown file is the only new artifact created.
