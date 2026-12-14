# International Bank Account Number (IBAN)
Represents an IBAN as specified in ISO 13616.

```csharp
var iban = InternationalBankAccountNumber.Parse("nl20ingb0001234567");

iban.Country; // Country.NL
iban.Length; // 18
iban.ToString("F"); // NL20 INGB 0001 2345 67
iban.ToString("H"); // NL20Â INGBÂ 0001Â 2345Â 67 (with non-breaking spaces).
iban.ToString("O"); // NL20XXXXXXXXXXX567 (obfuscated).
```

## Performance

Qowaiv parses IBANs with a specialized span-based parser (no regex, minimal
allocations). See the
[Qowaiv IBAN vs IBAN.NET performance benchmark](../benchmarks/iban.md) for
reproducible BenchmarkDotNet results.

## Supported countries
An overview of all IBANs supported. IBANs for countries not included are
considered valid if their length is between 12 and 36, and if they satisfy
[ISO 7064 MOD-97-10](https://en.wikipedia.org/wiki/ISO/IEC_7064).

### Basic Bank Account Number
Abbreviated as BBAN, is a way of describing the IBAN (for a specific country).
* a: alphabetic
* c: alphanumeric 
* n: numeric

In this table, for countries with fixed characters (such as Costa Rica) those
are displayed as `[?]`. This is strictly not BBAN, but helps when generating
validator code.

### IBAN specifications

| Country                   | Chars | BBAN*           | Check | IBAN Fields                               | Off. | Example                                   |
|:--------------------------|:-----:|:----------------|:-----:|:------------------------------------------|:----:|:------------------------------------------|
| Andorra                   |    24 | 8n,12c          |       | ADkkÂ bbbbÂ ssssÂ ccccÂ ccccÂ cccc             | yes  | AD12Â 0001Â 2030Â 2003Â 5910Â 0100             |
| UnitedÂ ArabÂ Emirates      |    23 | 19n             |       | AEkkÂ bbbcÂ ccccÂ ccccÂ ccccÂ ccc              | yes  | AE95Â 0210Â 0000Â 0069Â 3123Â 456              |
| Albania                   |    28 | 8n,16c          |       | ALkkÂ bbbsÂ sssxÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | AL47Â 2121Â 1009Â 0000Â 0002Â 3569Â 8741        |
| Austria                   |    20 | 16n             |       | ATkkÂ bbbbÂ bcccÂ ccccÂ cccc                  | yes  | AT61Â 1904Â 3002Â 3457Â 3201                  |
| Azerbaijan                |    28 | 4a,20c          |       | AZkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | AZ21Â NABZÂ 0000Â 0000Â 1370Â 1000Â 1944        |
| BosniaÂ andÂ Herzegovina    |    20 | 16n             |    39 | BAkkÂ bbbsÂ ssccÂ ccccÂ ccxx                  | yes  | BA39Â 1290Â 0794Â 0102Â 8494                  |
| Belgium                   |    16 | 12n             |       | BEkkÂ bbbcÂ ccccÂ ccxx                       | yes  | BE68Â 5390Â 0754Â 7034                       |
| Bulgaria                  |    22 | 4a,6n,8c        |       | BGkkÂ bbbbÂ ssssÂ ttccÂ ccccÂ cc               | yes  | BG80Â BNBGÂ 9661Â 1020Â 3456Â 78               |
| Bahrain                   |    22 | 4a,14c          |       | BHkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ cc               | yes  | BH29Â BMAGÂ 1299Â 1234Â 56BHÂ 00               |
| Burundi                   |    27 | 23n             |       | BIkkÂ bbbbÂ bsssÂ ssccÂ ccccÂ ccccÂ ccc         | yes  | BI13Â 2000Â 1100Â 0100Â 0012Â 3456Â 789         |
| Brazil                    |    29 | 23n,1a,1c       |       | BRkkÂ bbbbÂ bbbbÂ ssssÂ scccÂ ccccÂ ccctÂ n      | yes  | BR97Â 0036Â 0305Â 0000Â 1000Â 9795Â 493PÂ 1      |
| Belarus                   |    28 | 4c,4n,16c       |       | BYkkÂ bbbbÂ aaaaÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | BY13Â NBRBÂ 3600Â 9000Â 0000Â 2Z00Â AB00        |
| Switzerland               |    21 | 5n,12c          |       | CHkkÂ bbbbÂ bcccÂ ccccÂ ccccÂ c                | yes  | CH36Â 0838Â 7000Â 0010Â 8017Â 3                |
| CostaÂ Rica                |    22 | [0],17n         |       | CRkkÂ 0bbbÂ ccccÂ ccccÂ ccccÂ cc               | yes  | CR05Â 0152Â 0200Â 1026Â 2840Â 66               |
| Cyprus                    |    28 | 8n,16c          |       | CYkkÂ bbbsÂ ssssÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | CY17Â 0020Â 0128Â 0000Â 0012Â 0052Â 7600        |
| Czechia                   |    24 | 20n             |       | CZkkÂ bbbbÂ ppppÂ ppccÂ ccccÂ cccc             | yes  | CZ65Â 0800Â 0000Â 1920Â 0014Â 5399             |
| Germany                   |    22 | 18n             |       | DEkkÂ bbbbÂ bbbbÂ ccccÂ ccccÂ cc               | yes  | DE68Â 2105Â 0170Â 0012Â 3456Â 78               |
| Djibouti                  |    27 | 23n             |       | DJkkÂ bbbbÂ bsssÂ ssccÂ ccccÂ ccccÂ ccc         | yes  | DJ21Â 1000Â 2010Â 0104Â 0994Â 3020Â 008         |
| Denmark                   |    18 | 14n             |       | DKkkÂ bbbbÂ ccccÂ ccccÂ cx                    | yes  | DK50Â 0040Â 0440Â 1162Â 43                    |
| DominicanÂ Republic        |    28 | 4c,20n          |       | DOkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | DO22Â ACAUÂ 0000Â 0000Â 0001Â 2345Â 6789        |
| Estonia                   |    20 | 16n             |       | EEkkÂ bbssÂ ccccÂ ccccÂ cccx                  | yes  | EE38Â 2200Â 2210Â 2014Â 5685                  |
| Egypt                     |    29 | 25n             |       | EGkkÂ bbbbÂ ssssÂ ccccÂ ccccÂ ccccÂ ccccÂ c      | yes  | EG38Â 0019Â 0005Â 0000Â 0000Â 2631Â 8000Â 2      |
| Spain                     |    24 | 20n             |       | ESkkÂ bbbbÂ ssssÂ xxccÂ ccccÂ cccc             | yes  | ES91Â 2100Â 0418Â 4502Â 0005Â 1332             |
| Finland                   |    18 | 14n             |       | FIkkÂ bbbbÂ bbccÂ ccccÂ cx                    | yes  | FI21Â 1234Â 5600Â 0007Â 85                    |
| FalklandÂ Islands          |    18 | 2a,12n          |       | FKkkÂ bbccÂ ccccÂ ccccÂ cc                    | yes  | FK88Â SC12Â 3456Â 7890Â 12                    |
| FaroeÂ Islands             |    18 | 14n             |       | FOkkÂ bbbbÂ ccccÂ ccccÂ cx                    | yes  | FO20Â 0040Â 0440Â 1162Â 43                    |
| France                    |    27 | 10n,11c,2n      |       | FRkkÂ bbbbÂ bsssÂ ssccÂ ccccÂ ccccÂ cxx         | yes  | FR14Â 2004Â 1010Â 0505Â 0001Â 3M02Â 606         |
| UnitedÂ Kingdom            |    22 | 4a,14n          |       | GBkkÂ bbbbÂ ssssÂ ssccÂ ccccÂ cc               | yes  | GB46Â BARCÂ 2078Â 9863Â 2748Â 45               |
| Georgia                   |    22 | 2a,16n          |       | GEkkÂ bbccÂ ccccÂ ccccÂ ccccÂ cc               | yes  | GE29Â NB00Â 0000Â 0101Â 9049Â 17               |
| Gibraltar                 |    23 | 4a,15c          |       | GIkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccc              | yes  | GI75Â NWBKÂ 0000Â 0000Â 7099Â 453              |
| Greenland                 |    18 | 14n             |       | GLkkÂ bbbbÂ ccccÂ ccccÂ cx                    | yes  | GL20Â 0040Â 0440Â 1162Â 43                    |
| Greece                    |    27 | 7n,16c          |       | GRkkÂ bbbsÂ ssscÂ ccccÂ ccccÂ ccccÂ ccc         | yes  | GR16Â 0110Â 1250Â 0000Â 0001Â 2300Â 695         |
| Guatemala                 |    28 | 24c             |       | GTkkÂ bbbbÂ mmttÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | GT82Â TRAJÂ 0102Â 0000Â 0012Â 1002Â 9690        |
| Honduras                  |    28 | 4a,20n          |       | HNkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | HN54Â PISAÂ 0000Â 0000Â 0000Â 0012Â 3124        |
| Croatia                   |    21 | 17n             |       | HRkkÂ bbbbÂ bbbcÂ ccccÂ ccccÂ c                | yes  | HR12Â 1001Â 0051Â 8630Â 0016Â 0                |
| Hungary                   |    28 | 24n             |       | HUkkÂ bbbsÂ sssxÂ ccccÂ ccccÂ ccccÂ cccx        | yes  | HU42Â 1177Â 3016Â 1111Â 1018Â 0000Â 0000        |
| Ireland                   |    22 | 4a,14n          |       | IEkkÂ qqqqÂ bbbbÂ bbccÂ ccccÂ cc               | yes  | IE29Â AIBKÂ 9311Â 5212Â 3456Â 78               |
| Israel                    |    23 | 19n             |       | ILkkÂ bbbsÂ ssccÂ ccccÂ ccccÂ ccc              | yes  | IL62Â 0108Â 0000Â 0009Â 9999Â 999              |
| Iraq                      |    23 | 4a,15n          |       | IQkkÂ bbbbÂ ssscÂ ccccÂ ccccÂ ccc              | yes  | IQ98Â NBIQÂ 8501Â 2345Â 6789Â 012              |
| Iceland                   |    26 | 22n             |       | ISkkÂ bbssÂ ttccÂ ccccÂ iiiiÂ iiiiÂ ii          | yes  | IS14Â 0159Â 2600Â 7654Â 5510Â 7303Â 39          |
| Italy                     |    27 | 1a,10n,12c      |       | ITkkÂ xbbbÂ bbssÂ ssscÂ ccccÂ ccccÂ ccc         | yes  | IT60Â X054Â 2811Â 1010Â 0000Â 0123Â 456         |
| Jordan                    |    30 | 4a,4n,18c       |       | JOkkÂ bbbbÂ ssssÂ ccccÂ ccccÂ ccccÂ ccccÂ cc     | yes  | JO94Â CBJOÂ 0010Â 0000Â 0000Â 0131Â 0003Â 02     |
| Kuwait                    |    30 | 4a,22c          |       | KWkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccccÂ ccccÂ cc     | yes  | KW81Â CBKUÂ 0000Â 0000Â 0000Â 1234Â 5601Â 01     |
| Kazakhstan                |    20 | 3n,13c          |       | KZkkÂ bbbcÂ ccccÂ ccccÂ cccc                  | yes  | KZ75Â 125KÂ ZT20Â 6910Â 0100                  |
| Lebanon                   |    28 | 4n,20c          |       | LBkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | LB30Â 0999Â 0000Â 0001Â 0019Â 2557Â 9115        |
| SaintÂ Lucia               |    32 | 4a,24c          |       | LCkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccccÂ ccccÂ cccc   | yes  | LC55Â HEMMÂ 0001Â 0001Â 0012Â 0012Â 0002Â 3015   |
| Liechtenstein             |    21 | 5n,12c          |       | LIkkÂ bbbbÂ bcccÂ ccccÂ ccccÂ c                | yes  | LI21Â 0881Â 0000Â 2324Â 013AÂ A                |
| Lithuania                 |    20 | 16n             |       | LTkkÂ bbbbÂ bcccÂ ccccÂ cccc                  | yes  | LT12Â 1000Â 0111Â 0100Â 1000                  |
| Luxembourg                |    20 | 3n,13c          |       | LUkkÂ bbbcÂ ccccÂ ccccÂ cccc                  | yes  | LU28Â 0019Â 4006Â 4475Â 0000                  |
| Latvia                    |    21 | 4a,13c          |       | LVkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ c                | yes  | LV80Â BANKÂ 0000Â 4351Â 9500Â 1                |
| Libya                     |    25 | 21n             |       | LYkkÂ bbbsÂ ssccÂ ccccÂ ccccÂ ccccÂ c           | yes  | LY83Â 0020Â 4800Â 0020Â 1001Â 2036Â 1           |
| Monaco                    |    27 | 10n,11c,2n      |       | MCkkÂ bbbbÂ bsssÂ ssccÂ ccccÂ ccccÂ cxx         | yes  | MC11Â 1273Â 9000Â 7000Â 1111Â 1000Â H79         |
| Moldova                   |    24 | 20c             |       | MDkkÂ bbccÂ ccccÂ ccccÂ ccccÂ cccc             | yes  | MD24Â AG00Â 0225Â 1000Â 1310Â 4168             |
| Montenegro                |    22 | 18n             |    25 | MEkkÂ bbbcÂ ccccÂ ccccÂ ccccÂ xx               | yes  | ME25Â 5050Â 0001Â 2345Â 6789Â 51               |
| NorthÂ Macedonia           |    19 | 3n,10c,2n       |    07 | MKkkÂ bbbcÂ ccccÂ ccccÂ cxx                   | yes  | MK07Â 2501Â 2000Â 0058Â 984                   |
| Mongolia                  |    20 | 4n,12n          |       | MNkkÂ bbbbÂ ccccÂ ccccÂ cccc                  | yes  | MN58Â 0050Â 0991Â 2345Â 6789                  |
| Mauritania                |    27 | 23n             |    13 | MRkkÂ bbbbÂ bsssÂ ssccÂ ccccÂ ccccÂ cxx         | yes  | MR13Â 0002Â 0001Â 0100Â 0012Â 3456Â 753         |
| Malta                     |    31 | 4a,5n,18c       |       | MTkkÂ bbbbÂ ssssÂ scccÂ ccccÂ ccccÂ ccccÂ ccc    | yes  | MT84Â MALTÂ 0110Â 0001Â 2345Â MTLCÂ AST0Â 01S    |
| Mauritius                 |    30 | 4a,16n,[000],3a |       | MUkkÂ bbbbÂ bbssÂ ccccÂ ccccÂ ccccÂ 000mÂ mm     | yes  | MU17Â BOMMÂ 0101Â 1010Â 3030Â 0200Â 000MÂ UR     |
| Nicaragua                 |    28 | 4a,20n          |       | NIkkÂ aaaaÂ ccccÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | NI91Â BAMCÂ 0112Â 0203Â 0000Â 0355Â 8124        |
| Netherlands               |    18 | 4a,10n          |       | NLkkÂ bbbbÂ ccccÂ ccccÂ cx                    | yes  | NL20Â INGBÂ 0001Â 2345Â 67                    |
| Norway                    |    15 | 11n             |       | NOkkÂ bbbbÂ ccccÂ ccx                        | yes  | NO93Â 8601Â 1117Â 947                        |
| Oman                      |    23 | 3n,16c          |       | OMkkÂ bbbcÂ ccccÂ ccccÂ ccccÂ ccc              | yes  | OM34Â 0180Â 0104Â 7042Â 8485Â 001              |
| Pakistan                  |    24 | 4a,16c          |       | PKkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ cccc             | yes  | PK36Â SCBLÂ 0000Â 0011Â 2345Â 6702             |
| Poland                    |    28 | 24n             |       | PLkkÂ bbbbÂ bbbbÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | PL61Â 1090Â 1014Â 0000Â 0712Â 1981Â 2874        |
| Palestine                 |    29 | 4a,21c          |       | PSkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccccÂ ccccÂ c      | yes  | PS92Â PALSÂ 0000Â 0000Â 0400Â 1234Â 5670Â 2      |
| Portugal                  |    25 | 21n             |    50 | PTkkÂ bbbbÂ ssssÂ ccccÂ ccccÂ cccxÂ x           | yes  | PT50Â 0002Â 0123Â 1234Â 5678Â 9015Â 4           |
| Qatar                     |    29 | 4a,21c          |       | QAkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccccÂ ccccÂ c      | yes  | QA58Â DOHBÂ 0000Â 1234Â 5678Â 90ABÂ CDEFÂ G      |
| Romania                   |    24 | 4a,16c          |       | ROkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ cccc             | yes  | RO49Â AAAAÂ 1B31Â 0075Â 9384Â 0000             |
| Serbia                    |    22 | 18n             |    35 | RSkkÂ bbbcÂ ccccÂ ccccÂ ccccÂ xx               | yes  | RS35Â 2600Â 0560Â 1001Â 6113Â 79               |
| Russia                    |    33 | 14n,15c         |       | RUkkÂ bbbbÂ bbbbÂ bsssÂ ssccÂ ccccÂ ccccÂ ccccÂ c | yes  | RU02Â 0445Â 2560Â 0407Â 0281Â 0412Â 3456Â 7890Â 1 |
| SaudiÂ Arabia              |    24 | 2n,18c          |       | SAkkÂ bbccÂ ccccÂ ccccÂ ccccÂ cccc             | yes  | SA84Â 4000Â 0108Â 0540Â 1173Â 0013             |
| Seychelles                |    31 | 4a,20n,3a       |       | SCkkÂ bbbbÂ bbÂ ssÂ ccccÂ ccccÂ ccccÂ ccccÂ mmm   | yes  | SC18Â SSCBÂ 1101Â 0000Â 0000Â 0000Â 1497Â USD    |
| Sudan                     |    18 | 14n             |       | SDkkÂ bbccÂ ccccÂ ccccÂ cc                    | yes  | SD21Â 2901Â 0501Â 2340Â 01                    |
| Sweden                    |    24 | 20n             |       | SEkkÂ bbbcÂ ccccÂ ccccÂ ccccÂ cccx             | yes  | SE35Â 5000Â 0000Â 0549Â 1000Â 0003             |
| Slovenia                  |    19 | 15n             |    56 | SIkkÂ bbssÂ scccÂ ccccÂ cxx                   | yes  | SI56Â 1910Â 0000Â 0123Â 438                   |
| Slovakia                  |    24 | 20n             |       | SKkkÂ bbbbÂ ppppÂ ppccÂ ccccÂ cccc             | yes  | SK31Â 1200Â 0000Â 1987Â 4263Â 7541             |
| SanÂ Marino                |    27 | 1a,10n,12c      |       | SMkkÂ xbbbÂ bbssÂ ssscÂ ccccÂ ccccÂ ccc         | yes  | SM86Â U032Â 2509Â 8000Â 0000Â 0270Â 100         |
| Somalia                   |    23 | 19n             |       | SOkkÂ bbbbÂ ssscÂ ccccÂ ccccÂ ccc              | yes  | SO31Â 0011Â 0010Â 0172Â 1000Â 063              |
| SaoÂ TomÃ©Â andÂ PrÃ­ncipe     |    25 | 21n             |       | STkkÂ bbbbÂ ssssÂ ccccÂ ccccÂ ccccÂ c           | yes  | ST23Â 0001Â 0001Â 0051Â 8453Â 1014Â 6           |
| ElÂ Salvador               |    28 | 4a,20n          |       | SVkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ ccccÂ cccc        | yes  | SV62Â CENRÂ 0000Â 0000Â 0000Â 0070Â 0025        |
| Timor-Leste               |    23 | 19n             |    38 | TLkkÂ bbbcÂ ccccÂ ccccÂ ccccÂ cxx              | yes  | TL38Â 0010Â 0123Â 4567Â 8910Â 106              |
| Tunisia                   |    24 | 20n             |    59 | TNkkÂ bbssÂ scccÂ ccccÂ ccccÂ ccxx             | yes  | TN59Â 1000Â 6035Â 1835Â 9847Â 8831             |
| TÃ¼rkiye                   |    26 | 5n,[0],16c      |       | TRkkÂ bbbbÂ b0ccÂ ccccÂ ccccÂ ccccÂ cc          | yes  | TR33Â 0006Â 1005Â 1978Â 6457Â 8413Â 26          |
| Ukraine                   |    29 | 6n,19c          |       | UAkkÂ bbbbÂ bbccÂ ccccÂ ccccÂ ccccÂ ccccÂ c      | yes  | UA21Â 3996Â 2200Â 0002Â 6007Â 2335Â 6600Â 1      |
| HolyÂ See                  |    22 | 18n             |       | VAkkÂ bbbcÂ ccccÂ ccccÂ ccccÂ cc               | yes  | VA59Â 0011Â 2300Â 0012Â 3456Â 78               |
| VirginÂ Islands            |    24 | 4a,16n          |       | VGkkÂ bbbbÂ ccccÂ ccccÂ ccccÂ cccc             | yes  | VG96Â VPVGÂ 0000Â 0123Â 4567Â 8901             |
| Kosovo                    |    20 | 16n             |       | XKkkÂ bbbbÂ ccccÂ ccccÂ cccc                  | yes  | XK05Â 1212Â 0123Â 4567Â 8906                  |
| Yemen                     |    30 | 4a,4n,18c       |       | YEkkÂ bbbbÂ ssssÂ ccccÂ ccccÂ ccccÂ ccccÂ cc     | yes  | YE09Â YECOÂ 0016Â 0000Â 0000Â 1234Â 5601Â 01     |
| Angola                    |    25 | 21n             |       | AOkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ n           | no   | AO06Â 0044Â 0000Â 6729Â 5030Â 1010Â 2           |
| BurkinaÂ Faso              |    28 | 2c,22n          |       | BFkkÂ ccnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnn        | no   | BF42Â BF08Â 4010Â 1300Â 4635Â 7400Â 0390        |
| Benin                     |    28 | 2c,22n          |       | BJkkÂ ccnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnn        | no   | BJ66Â BJ06Â 1010Â 0100Â 1443Â 9000Â 0769        |
| CentralÂ AfricanÂ Republic  |    27 | 23n             |       | CFkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnn         | no   | CF42Â 2000Â 1000Â 0101Â 2006Â 9700Â 160         |
| Congo                     |    27 | 23n             |       | CGkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnn         | no   | CG39Â 3001Â 1000Â 1010Â 1345Â 1300Â 019         |
| CÃ´teÂ d'Ivoire             |    28 | 2a,22n          |       | CIkkÂ aannÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnn        | no   | CI15Â QO48Â 7501Â 9424Â 6931Â 1090Â 1733        |
| Cameroon                  |    27 | 23n             |       | CMkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnn         | no   | CM21Â 1000Â 2000Â 3002Â 7797Â 6315Â 008         |
| CaboÂ Verde                |    25 | 21n             |       | CVkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ n           | no   | CV64Â 0005Â 0000Â 0020Â 1082Â 1514Â 4           |
| Algeria                   |    26 | 22n             |       | DZkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nn          | no   | DZ58Â 0002Â 1000Â 0111Â 3000Â 0005Â 70          |
| Gabon                     |    27 | 23n             |       | GAkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnn         | no   | GA21Â 4002Â 1010Â 0320Â 0189Â 0020Â 126         |
| EquatorialÂ Guinea         |    27 | 23n             |       | GQkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnn         | no   | GQ70Â 5000Â 2001Â 0037Â 1522Â 8190Â 196         |
| Guinea-Bissau             |    25 | 2c,19n          |       | GWkkÂ ccnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ n           | no   | GW04Â GW14Â 3001Â 0181Â 8006Â 3760Â 1           |
| Iran                      |    26 | 22n             |       | IRkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nn          | no   | IR58Â 0540Â 1051Â 8002Â 1273Â 1130Â 07          |
| Comoros                   |    27 | 23n             |       | KMkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnn         | no   | KM46Â 0000Â 5000Â 0100Â 1090Â 4400Â 137         |
| Morocco                   |    28 | 24n             |       | MAkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnn        | no   | MA64Â 0115Â 1900Â 0001Â 2050Â 0053Â 4921        |
| Madagascar                |    27 | 23n             |       | MGkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnn         | no   | MG46Â 0000Â 5030Â 0712Â 8942Â 1016Â 045         |
| Mali                      |    28 | 2c,22n          |       | MLkkÂ ccnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnn        | no   | ML13Â ML01Â 6012Â 0102Â 6001Â 0066Â 8497        |
| Mozambique                |    25 | 21n             |       | MZkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ n           | no   | MZ97Â 1234Â 1234Â 1234Â 1234Â 1234Â 1           |
| Niger                     |    28 | 2a,22n          |       | NEkkÂ aannÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnn        | no   | NE58Â NE03Â 8010Â 0100Â 1303Â 0500Â 0268        |
| Senegal                   |    28 | 2a,22n          |       | SNkkÂ aannÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnn        | no   | SN05Â TI80Â 0835Â 4151Â 5881Â 3959Â 8706        |
| Chad                      |    27 | 23n             |       | TDkkÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnn         | no   | TD89Â 6000Â 2000Â 0102Â 7109Â 1600Â 153         |
| Togo                      |    28 | 2a,22n          |       | TGkkÂ aannÂ nnnnÂ nnnnÂ nnnnÂ nnnnÂ nnnn        | no   | TG53Â TG00Â 9060Â 4310Â 3465Â 0040Â 0070        |
{: data-flags="Example"}

Source: [Wikipedia](https://en.wikipedia.org/wiki/International_Bank_Account_Number)

