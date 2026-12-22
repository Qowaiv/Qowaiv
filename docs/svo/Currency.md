# Currency
Represents a currency based on an ISO 4217 code.

```csharp
var currency = Currency.Parse("EUR");

currency.IsoCode;        // "EUR"
currency.IsoNumericCode; // 978
currency.EnglishName;    // "Euro"
currency.Symbol;         // "€"
currency.Digits;         // 2: the number of digits after the decimal separator
currency.StartDate;      // 2002-01-01
currency.EndDate;        // null: still in use
```

## Parsing
`Parse` and `TryParse` accept the code, the numeric code, the symbol and the English name, in any
casing. With a culture, they also accept the name in that culture's language.

```csharp
Currency.Parse("eur");  // EUR
Currency.Parse("978");  // EUR
Currency.Parse("€");    // EUR
Currency.Parse("euro"); // EUR
Currency.Parse("Amerikaanse dollar", new CultureInfo("nl-NL")); // USD
Currency.Parse("?");    // Currency.Unknown
```

A symbol that several currencies share is read as one of them: `$` as USD (AUD and BBD use it too),
and `¥` as JPY (CNY uses it too).

In JSON, a currency is its code (`"EUR"`); a number is read as the numeric code (`978`).

## Formatting

| Format         | Gives                              | EUR    |
|:---------------|:-----------------------------------|:-------|
| `n` (default)  | the code                           | `EUR`  |
| `i`            | the code                           | `EUR`  |
| `0`            | the numeric code                   | `978`  |
| `s` or `$`     | the symbol                         | `€`    |
| `e`            | the English name                   | `Euro` |
| `f`            | the name in the culture's language | `Euro` |

```csharp
Currency.USD.ToString("f", new CultureInfo("nl-NL")); // Amerikaanse dollar
```

A currency is also a format provider: a number formatted with `C` gets the currency's symbol and
digits, and the culture's separators.

```csharp
1234.5m.ToString("C", Currency.EUR); // €1,234.50 (en-US), € 1.234,50 (nl-NL)
1234.5m.ToString("C", Currency.JPY); // ¥1,235 (en-US): the yen has no digits after the separator
```

## Money
A number plus a currency gives [Money](Money.md):

```csharp
Money money = 12.5 + Currency.EUR; // € 12,50 (nl-NL)
```

`Currency.Current` is the currency of the current culture's country: EUR for nl-NL, USD for es-EC,
and `Currency.Empty` for a culture without a country, such as en. `Money.Create(decimal)` uses it.

## Past and present
Qowaiv also knows currencies that are no longer in use, such as the Dutch guilder, and which country
used which currency when.

```csharp
Currency.NLG.ExistsOnDate(new Date(2001, 12, 31)); // true
Currency.NLG.ExistsOnDate(new Date(2002, 03, 01)); // false
Country.NL.GetCurrency(new Date(2001, 12, 31));    // NLG
Currency.EUR.GetCountries(Clock.Today());          // AD, AT, AX, BE, BG, ...
Currency.GetExisting();                            // the currencies in use today
Currency.AllCurrencies;                            // all of them
```

Which currency each country used in which period is listed in
[Countries and currencies](CountriesAndCurrencies.md).

## All currencies
The currencies in Qowaiv's data: 227, of which 178 have no end date. For a currency
without an end date, Countries lists the countries that use it (on 7 December 2026); for the others, every
country that used it. An empty number or start date is one Qowaiv doesn't have. Besides English, the
names come in 12 languages (`GetDisplayName(culture)`).

| Code | Num | Name | Symbol | Digits | Start date | End date | Countries |
|:---|--:|:---|:---|--:|:---|:---|:---|
| ADP |  | Andorran peseta | ₧ | 0 |  | 2001-12-31 | AD |
| AED | 784 | United Arab Emirates dirham |  | 2 |  | - | AE |
| AFN | 971 | Afghan afghani | ؋ | 2 |  | - | AF |
| ALL | 008 | Albanian lek | Lekë | 2 |  | - | AL |
| AMD | 051 | Armenian dram | ֏ | 2 |  | - | AM |
| ANG | 532 | Netherlands Antillean guilder | NAf. | 2 |  | 2025-03-30 | ANHH, CW, SX |
| AOA | 973 | Angolan kwanza | Kz | 2 |  | - | AO |
| ARS | 032 | Argentine peso |  | 2 |  | - | AR |
| ATS |  | Austrian schilling |  | 0 |  | 2001-12-31 | AT |
| AUD | 036 | Australian dollar | $ | 2 |  | - | AU, CC, CX, HM, KI, NF, NR, TV |
| AWG | 533 | Aruban florin |  | 2 |  | - | AW |
| AZN | 944 | Azerbaijani manat | ₼ | 2 |  | - | AZ |
| BAM | 977 | Bosnia and Herzegovina convertible mark |  | 2 |  | - | BA |
| BBD | 052 | Barbados dollar | $ | 2 |  | - | BB |
| BDT | 050 | Bangladeshi taka | ৳ | 2 |  | - | BD |
| BEF |  | Belgian franc |  | 0 |  | 2001-12-31 | BE |
| BGN | 975 | Bulgarian lev | лв. | 2 |  | 2025-12-31 | BG |
| BHD | 048 | Bahraini dinar |  | 3 |  | - | BH |
| BIF | 108 | Burundian franc |  | 0 |  | - | BI |
| BMD | 060 | Bermudian dollar |  | 2 |  | - | BM |
| BND | 096 | Brunei dollar |  | 2 |  | - | BN |
| BOB | 068 | Boliviano |  | 2 |  | - | BO |
| BOV | 984 | Bolivian Mvdol |  | 2 |  | - |  |
| BRL | 986 | Brazilian real |  | 2 |  | - | BR |
| BSD | 044 | Bahamian dollar |  | 2 |  | - | BS |
| BTN | 064 | Bhutanese ngultrum |  | 2 |  | - | BT |
| BWP | 072 | Botswana pula | P | 2 |  | - | BW |
| BYN | 933 | Belarusian ruble |  | 2 | 2016-07-01 | - | BY |
| BYR | 974 | Belarusian ruble |  | 0 |  | 2016-06-30 | BY |
| BZD | 084 | Belize dollar |  | 2 |  | - | BZ |
| CAD | 124 | Canadian dollar |  | 2 |  | - | CA |
| CDF | 976 | Congolese franc |  | 2 |  | - | CD |
| CHE | 947 | WIR Euro |  | 2 |  | - |  |
| CHF | 756 | Swiss franc |  | 2 |  | - | CH, LI |
| CHW | 948 | WIR Franc |  | 2 |  | - |  |
| CLF | 990 | Unidad de Fomento |  | 0 |  | - |  |
| CLP | 152 | Chilean peso |  | 0 |  | - | CL |
| CNH | 156 | Chinese yuan when traded in Hong Kong |  | 2 |  | - |  |
| CNY | 156 | Chinese yuan | ¥ | 2 |  | - | CN |
| COP | 170 | Colombian peso |  | 2 |  | - | CO |
| COU | 970 | Unidad de Valor Real |  | 4 |  | - |  |
| CRC | 188 | Costa Rican colon | ₡ | 2 |  | - | CR |
| CSD | 891 | Serbian dinar |  | 2 | 2003-07-03 | 2005-12-31 | CSXX |
| CSK | 200 | Czechoslovak koruna |  | 0 | 1919-04-10 | 1993-02-08 | CSHH |
| CUC | 931 | Cuban convertible peso |  | 2 |  | - |  |
| CUP | 192 | Cuban peso |  | 2 |  | - | CU |
| CVE | 132 | Cape Verde escudo |  | 0 |  | - | CV |
| CYP |  | Cypriot pound |  | 0 |  | 2007-12-31 | CY |
| CZK | 203 | Czech koruna | Kč | 2 |  | - | CZ |
| DDM | 278 | East German Mark |  | 0 | 1948-06-21 | 1990-06-30 | DDDE |
| DEM |  | German mark |  | 2 |  | 2001-12-31 | DDDE, DE |
| DJF | 262 | Djiboutian franc |  | 0 |  | - | DJ |
| DKK | 208 | Danish krone |  | 2 |  | - | DK, FO, GL |
| DOP | 214 | Dominican peso |  | 2 |  | - | DO |
| DZD | 012 | Algerian dinar |  | 2 |  | - | DZ |
| ECS |  | Ecuadorian sucre |  | 0 |  | 2000-03-12 | EC |
| EEK |  | Estonian kroon |  | 0 |  | 2010-12-31 | EE |
| EGP | 818 | Egyptian pound |  | 2 |  | - | EG |
| ERN | 232 | Eritrean nakfa |  | 2 |  | - | ER |
| ESP |  | Spanish peseta | ₧ | 0 |  | 2001-12-31 | ES |
| ETB | 230 | Ethiopian birr |  | 2 |  | - | ET |
| EUR | 978 | Euro | € | 2 | 2002-01-01 | - | AD, AT, AX, BE, BG, BL, CY, DE, EE, ES, FI, FR, GF, GP, GR, HR, IE, IT, LT, LU, LV, MC, ME, MF, MQ, MT, NL, PM, PT, RE, SI, SK, SM, TF, VA, XK, YT |
| FIM |  | Finnish markka |  | 0 |  | 2001-12-31 | AX, FI |
| FJD | 242 | Fiji dollar |  | 2 |  | - | FJ |
| FKP | 238 | Falkland Islands pound |  | 2 |  | - | FK |
| FRF |  | French franc |  | 0 |  | 2001-12-31 | BL, FR, GF, GP, MQ, PM, RE, TF, YT |
| GBP | 826 | Pound sterling | £ | 2 |  | - | GB, GG, GS, IM, JE |
| GEL | 981 | Georgian lari | ₾ | 2 |  | - | GE |
| GHS | 936 | Ghanaian cedi |  | 2 |  | - | GH |
| GIP | 292 | Gibraltar pound |  | 2 |  | - | GI |
| GMD | 270 | Gambian dalasi |  | 2 |  | - | GM |
| GNF | 324 | Guinean franc |  | 0 |  | - | GN |
| GRD |  | Greek drachma |  | 0 |  | 2001-12-31 | GR |
| GTQ | 320 | Guatemalan quetzal |  | 2 |  | - | GT |
| GYD | 328 | Guyanese dollar |  | 2 |  | - | GY |
| HKD | 344 | Hong Kong dollar |  | 2 |  | - | HK |
| HNL | 340 | Honduran lempira |  | 2 |  | - | HN |
| HRK | 191 | Croatian kuna |  | 2 |  | 2022-12-31 | HR |
| HTG | 332 | Haitian gourde |  | 2 |  | - | HT |
| HUF | 348 | Hungarian forint |  | 2 |  | - | HU |
| IDR | 360 | Indonesian rupiah |  | 2 |  | - | ID |
| IEP |  | Irish pound |  | 0 |  | 2001-12-31 | IE |
| ILS | 376 | Israeli new shekel | ₪ | 2 |  | - | IL, PS |
| INR | 356 | Indian rupee | ₹ | 2 |  | - | IN |
| IQD | 368 | Iraqi dinar |  | 3 |  | - | IQ |
| IRR | 364 | Iranian rial |  | 2 |  | - | IR |
| ISK | 352 | Icelandic króna |  | 0 |  | - | IS |
| ITL |  | Italian lira |  | 0 |  | 2001-12-31 | IT |
| JMD | 388 | Jamaican dollar |  | 2 |  | - | JM |
| JOD | 400 | Jordanian dinar |  | 3 |  | - | JO |
| JPY | 392 | Japanese yen | ¥ | 0 |  | - | JP |
| KES | 404 | Kenyan shilling |  | 2 |  | - | KE |
| KGS | 417 | Kyrgyzstani som |  | 2 |  | - | KG |
| KHR | 116 | Cambodian riel | ៛ | 2 |  | - | KH |
| KMF | 174 | Comoro franc |  | 0 |  | - | KM |
| KPW | 408 | North Korean won |  | 2 |  | - | KP |
| KRW | 410 | South Korean won | ₩ | 0 |  | - | KR |
| KWD | 414 | Kuwaiti dinar |  | 3 |  | - | KW |
| KYD | 136 | Cayman Islands dollar |  | 2 |  | - | KY |
| KZT | 398 | Kazakhstani tenge | ₸ | 2 |  | - | KZ |
| LAK | 418 | Lao kip | ₭ | 2 |  | - | LA |
| LBP | 422 | Lebanese pound |  | 2 |  | - | LB |
| LKR | 144 | Sri Lankan rupee |  | 2 |  | - | LK |
| LRD | 430 | Liberian dollar |  | 2 |  | - | LR |
| LSL | 426 | Lesotho loti |  | 2 |  | - | LS |
| LTL | 440 | Lithuanian litas |  | 2 |  | 2014-12-31 | LT |
| LUF |  | Luxembourgish franc |  | 0 |  | 2001-12-31 | LU |
| LVL |  | Latvian lats |  | 0 |  | 2014-01-01 | LV |
| LYD | 434 | Libyan dinar |  | 3 |  | - | LY |
| MAD | 504 | Moroccan dirham |  | 2 |  | - | EH, MA |
| MCF |  | Monégasque franc |  | 0 |  | 2001-12-31 | MC |
| MDL | 498 | Moldovan leu |  | 2 |  | - | MD |
| MGA | 969 | Malagasy ariary |  | 2 |  | - | MG |
| MKD | 807 | Macedonian denar |  | 2 |  | - | MK |
| MMK | 104 | Myanmar kyat |  | 2 |  | - | MM |
| MNT | 496 | Mongolian tugrik | ₮ | 2 |  | - | MN |
| MOP | 446 | Macanese pataca |  | 2 |  | - | MO |
| MRO | 478 | Mauritanian ouguiya |  | 2 |  | 2017-12-31 | MR |
| MRU | 929 | Mauritanian ouguiya |  | 2 | 2018-01-01 | - | MR |
| MTL |  | Maltese lira |  | 0 |  | 2007-12-31 | MT |
| MUR | 480 | Mauritian rupee |  | 2 |  | - | MU |
| MVR | 462 | Maldivian rufiyaa | ރ. | 2 |  | - | MV |
| MWK | 454 | Malawian kwacha |  | 2 |  | - | MW |
| MXN | 484 | Mexican peso |  | 2 |  | - | MX |
| MXV | 979 | Mexican Unidad de Inversion (UDI) |  | 2 |  | - |  |
| MYR | 458 | Malaysian ringgit |  | 2 |  | - | MY |
| MZN | 943 | Mozambican metical |  | 2 |  | - | MZ |
| NAD | 516 | Namibian dollar |  | 2 |  | - | NA |
| NGN | 566 | Nigerian naira | ₦ | 2 |  | - | NG |
| NIO | 558 | Nicaraguan córdoba |  | 2 |  | - | NI |
| NLG |  | Dutch guilder | ƒ | 2 |  | 2001-12-31 | NL |
| NOK | 578 | Norwegian krone |  | 2 |  | - | BV, NO, SJ |
| NPR | 524 | Nepalese rupee | रु | 2 |  | - | NP |
| NZD | 554 | New Zealand dollar |  | 2 |  | - | CK, NU, NZ, PN, TK |
| OMR | 512 | Omani rial |  | 3 |  | - | OM |
| PAB | 590 | Panamanian balboa |  | 2 |  | - | PA |
| PEN | 604 | Peruvian nuevo sol |  | 2 |  | - | PE |
| PGK | 598 | Papua New Guinean kina |  | 2 |  | - | PG |
| PHP | 608 | Philippine peso | ₱ | 2 |  | - | PH |
| PKR | 586 | Pakistani rupee |  | 2 |  | - | PK |
| PLN | 985 | Polish złoty |  | 2 |  | - | PL |
| PTE |  | Portuguese escudo |  | 0 |  | 2001-12-31 | PT |
| PYG | 600 | Paraguayan guaraní | ₲ | 0 |  | - | PY |
| QAR | 634 | Qatari riyal |  | 2 |  | - | QA |
| RON | 946 | Romanian new leu |  | 2 |  | - | RO |
| RSD | 941 | Serbian dinar |  | 2 |  | - | RS |
| RUB | 643 | Russian ruble | ₽ | 2 |  | - | RU |
| RWF | 646 | Rwandan franc |  | 0 |  | - | RW |
| SAR | 682 | Saudi riyal |  | 2 |  | - | SA |
| SBD | 090 | Solomon Islands dollar |  | 2 |  | - | SB |
| SCR | 690 | Seychelles rupee |  | 2 |  | - | SC |
| SDG | 938 | Sudanese pound |  | 2 |  | - | SD |
| SEK | 752 | Swedish krona/kronor |  | 2 |  | - | SE |
| SGD | 702 | Singapore dollar |  | 2 |  | - | SG |
| SHP | 654 | Saint Helena pound |  | 2 |  | - | SH |
| SIT |  | Slovenian tolar |  | 0 |  | 2007-01-01 | SI |
| SKK |  | Slovak koruna |  | 0 |  | 2009-01-01 | SK |
| SLE | 925 | Sierra Leonean leone |  | 2 | 2022-07-01 | - | SL |
| SLL | 694 | Sierra Leonean leone |  | 2 |  | 2022-06-30 | SL |
| SML |  | Sammarinese lira |  | 0 |  | 2001-12-31 | SM |
| SOS | 706 | Somali shilling |  | 2 |  | - | SO |
| SRD | 968 | Surinamese dollar |  | 2 |  | - | SR |
| SSP | 728 | South Sudanese pound |  | 2 |  | - | SS |
| STD | 678 | São Tomé and Príncipe dobra |  | 2 |  | 2017-12-31 | ST |
| STN | 930 | São Tomé and Príncipe dobra |  | 2 | 2018-01-01 | - | ST |
| SUR |  | Soviet Union ruble |  | 0 |  | 1990-12-31 | SUHH |
| SYP | 760 | Syrian pound |  | 2 |  | - | SY |
| SZL | 748 | Swazi lilangeni |  | 2 |  | - | SZ |
| THB | 764 | Thai baht | ฿ | 2 |  | - | TH |
| TJS | 972 | Tajikistani somoni |  | 2 |  | - | TJ |
| TMT | 934 | Turkmenistani manat |  | 2 |  | - | TM |
| TND | 788 | Tunisian dinar |  | 3 |  | - | TN |
| TOP | 776 | Tongan paʻanga |  | 2 |  | - | TO |
| TRY | 949 | Turkish lira | ₺ | 2 |  | - | TR |
| TTD | 780 | Trinidad and Tobago dollar |  | 2 |  | - | TT |
| TWD | 901 | New Taiwan dollar |  | 2 |  | - | TW |
| TZS | 834 | Tanzanian shilling |  | 2 |  | - | TZ |
| UAH | 980 | Ukrainian hryvnia | ₴ | 2 |  | - | UA |
| UGX | 800 | Ugandan shilling |  | 0 |  | - | UG |
| USD | 840 | United States dollar | $ | 2 |  | - | AS, BQ, EC, FM, GU, IO, MH, MP, PR, PW, SV, TC, TL, UM, US, VG, VI |
| USN | 997 | United States dollar (next day) |  | 2 |  | - |  |
| USS | 998 | United States dollar (same day) |  | 2 |  | - |  |
| UYI | 940 | Uruguay Peso en Unidades Indexadas (URUIURUI) |  | 0 |  | - |  |
| UYU | 858 | Uruguayan peso |  | 2 |  | - | UY |
| UZS | 860 | Uzbekistan som |  | 2 |  | - | UZ |
| VAL |  | Vatican lira |  | 0 |  | 2001-12-31 | VA |
| VEF | 937 | Venezuelan bolívar |  | 2 |  | 2018-08-19 | VE |
| VES | 928 | Venezuelan sovereign bolívar |  | 2 | 2018-08-20 | - | VE |
| VND | 704 | Vietnamese dong | ₫ | 0 |  | - | VN |
| VUV | 548 | Vanuatu vatu |  | 0 |  | - | VU |
| WST | 882 | Samoan tala |  | 2 |  | - | WS |
| XAF | 950 | CFA franc BEAC |  | 0 |  | - | CF, CG, CM, GA, GQ, TD |
| XAG | 961 | Silver (one troy ounce) |  | 0 |  | - |  |
| XAU | 959 | Gold (one troy ounce) |  | 0 |  | - |  |
| XBA | 955 | European Composite Unit (EURCO) (bond market unit) |  | 0 |  | - |  |
| XBB | 956 | European Monetary Unit (E.M.U.-6) (bond market unit) |  | 0 |  | - |  |
| XBC | 957 | European Unit of Account 9 (E.U.A.-9) (bond market unit) |  | 0 |  | - |  |
| XBD | 958 | European Unit of Account 17(E.U.A.-17) (bond market unit) |  | 0 |  | - |  |
| XCD | 951 | East Caribbean dollar |  | 2 |  | - | AG, AI, DM, GD, KN, LC, MS, VC |
| XCG | 532 | Caribbean guilder |  | 2 | 2025-03-31 | - | CW, SX |
| XDR | 960 | Special drawing rights |  | 0 |  | - |  |
| XFU |  | UIC franc (special settlement currency) |  | 0 |  | - |  |
| XOF | 952 | CFA franc BCEAO |  | 0 |  | - | BF, BJ, CI, GW, ML, NE, SN, TG |
| XPD | 964 | Palladium (one troy ounce) |  | 0 |  | - |  |
| XPF | 953 | CFP franc (franc Pacifique) |  | 0 |  | - | NC, PF, WF |
| XPT | 962 | Platinum (one troy ounce) |  | 0 |  | - |  |
| XSU | 994 | SUCRE |  | 0 |  | - |  |
| XTS | 963 | Code reserved for testing purposes |  | 0 |  | - |  |
| XUA | 965 | ADB Unit of Account |  | 0 |  | - |  |
| XXX | 999 | No currency |  | 0 |  | - |  |
| YER | 886 | Yemeni rial |  | 2 |  | - | YE |
| YOU |  | Yugoslav dinar |  | 2 | 1993-10-01 | 1993-12-31 | YUCS |
| YUD |  | Yugoslav dinar |  | 2 | 1966-01-01 | 1989-12-31 | YUCS |
| YUG |  | Yugoslav dinar |  | 2 | 1994-01-01 | 1994-01-23 | YUCS |
| YUM | 891 | Yugoslav dinar |  | 2 | 1994-01-24 | 2003-07-02 | CSXX, YUCS |
| YUN |  | Yugoslav dinar |  | 2 | 1990-01-01 | 1992-06-30 | YUCS |
| YUR |  | Yugoslav dinar |  | 2 | 1992-07-01 | 1993-09-30 | YUCS |
| ZAR | 710 | South African rand |  | 2 |  | - | ZA |
| ZMW | 967 | Zambian kwacha |  | 2 |  | - | ZM |
| ZRN | 180 | Zaïrean new zaïre |  | 2 | 1993-01-01 | 1996-12-31 | ZRCD |
| ZRZ |  | Zaïrean zaïre |  | 3 |  | 1992-12-31 | ZRCD |
| ZWC |  | Zimbabwe dollar |  | 2 | 1970-02-17 | 1980-04-17 | ZW |
| ZWD | 716 | Zimbabwe dollar |  | 2 | 1980-04-18 | 2006-07-31 | ZW |
| ZWG | 924 | Zimbabwe Gold |  | 2 | 2024-04-08 | - | ZW |
| ZWL | 932 | Zimbabwe dollar |  | 2 | 2009-02-03 | 2024-04-07 | ZW |
| ZWN | 942 | Zimbabwe dollar |  | 2 | 2006-08-01 | 2008-07-31 | ZW |
| ZWR | 935 | Zimbabwe dollar |  | 2 | 2008-08-01 | 2009-02-02 | ZW |
{: .wrap-text}
