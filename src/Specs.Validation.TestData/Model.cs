using MathNet.Numerics.Random;
using Qowaiv;
using Qowaiv.Extensions;
using Qowaiv.Financial;
using Qowaiv.Globalization;
using Qowaiv.Humanizer;
using Qowaiv.Validation.TestData.Complex;
using Specs.Validation.TestData.Small;
using System.Collections.Immutable;
using System.Net;
using System.Text;
using static Qowaiv.YesNo;

namespace Specs.Validation.TestData;

public static class Data
{
    public static class Enums
    {
        public const int Iterations = 1_000_000;

        [Flags]
        public enum Bits
        {
            One = 1,
            Two = 2,
            Tre = 4,
            For = 8,
            Fiv = 16,
            Six = 32,
            Sev = 64,
            Eig = 128,
        };

        private static readonly HttpStatusCode[] codes = Enum.GetValues<HttpStatusCode>();

        public static readonly ImmutableArray<HttpStatusCode> Values = [.. Rnd.NextSequence(r => codes[r.Next(codes.Length)]).Take(1_000_000)];

        public static readonly ImmutableArray<Bits> Flags = [.. Rnd.NextSequence(r => (Bits)r.Next(256)).Take(1_000_000)];
    }

    public static SmallModel Small(int count)
    {
        var list = new List<SmallModel.Child>();

        for (var i = 0; i < count; i++)
        {
            var child = new SmallModel.Child
            {
                JustIgnore1 = Rnd.Next(0, 100),
                JustIgnore2 = Rnd.Next(0, 100),
                JustIgnore3 = Rnd.Next(0, 100),
                UseLessAnntation = Rnd.NextDouble() > 0.6,
                SomeChild = Rnd.Next() > 0.3
                ? new()
                {
                    JustIgnore1 = Rnd.Next(0, 100),
                    JustIgnore2 = Rnd.Next(0, 100),
                    JustIgnore3 = Rnd.Next(0, 100),
                    UseLessAnntation = Rnd.NextDouble() > 0.6,
                }
                : null,
            };

            list.Add(child);
        }
        return new()
        {
            JustIgnore1 = Rnd.Next(),
            JustIgnore2 = Rnd.Next(),
            JustIgnore3 = Rnd.Next(),
            Children = list,
        };
    }

    public static NotCircularModel NotCircular(int count)
    {
        var children = new NotCircularModel.Child[count];

        for (var i = 0; i < count; i++)
        {
            children[i] = new NotCircularModel.Child
            {
                JustIgnore1 = Rnd.Next(0, 100),
                JustIgnore2 = Rnd.Next(0, 100),
                JustIgnore3 = Rnd.Next(0, 100),
                UseLessAnntation = Rnd.NextDouble() > 0.6,
                Detail = new()
                {
                    JustIgnore1 = Rnd.Next(0, 100),
                    JustIgnore2 = Rnd.Next(0, 100),
                    JustIgnore3 = Rnd.Next(0, 100),
                },
            };
        }
        return new()
        {
            JustIgnore1 = Rnd.Next(),
            JustIgnore2 = Rnd.Next(),
            JustIgnore3 = Rnd.Next(),
            Children = children,
        };
    }

    public static OfferteAanvraag Complex => new()
    {
        HuidigeObjecten =
        [
            new()
            {
                 Adres = new()
                {
                    StraatNaam = Rnd.NextText(4, 16),
                    HuisNr = Rnd.Next(1, 200),
                    PlaatsNaam = Rnd.NextText(5, 10),
                    Land = Country.NL,
                    Postcode = PostalCode.Parse("2345BC")
                },
                TeVerkopenJN = Yes,
                VerkochtJN = No,
                VerkoopPrijs = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                VerkoopKosten = Rnd.NextAmount(500, 10_000).Round(-2),
                OverbruggingJN = Yes,
                Overbrugging = new()
                {
                    DuurInMnd = 6.Months(),
                    OverbruggingsBedrag = Rnd.NextAmount(40_000, 100_000).Round(-3),
                    RenteVastInMnd = 3.Months(),
                },
                HuidigeFinancieringJN = Yes,
                AanvragerBestaandeHypotheek = Rnd.NextText(12, 16),
                HuidigeFinancieringen =
                [
                    new()
                    {
                        AflossenJN = No,
                        FinancierBestaandeHypotheek = Rnd.NextEnum<MaatschappijType>(),
                        BestaandeHypotheekSaldo = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                        AflossingsvrijDeel = Rnd.NextAmount(40_000, 150_000).Round(-3),
                        OorsprHoofdsom = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                        BedragInschrijving = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                        BestaandeHypotheekNr = Rnd.NextText(5, 9),
                        Eigenwoningschuld = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                        RangOrde = 1,
                        BrutoHypotheekLasten = Rnd.NextAmount(400, 3_000).Round(2),
                        HuidigeLeningdelen =
                        [
                            new()
                            {
                                BelastingBox = BelastingBoxType.N03_Box_3,
                                AflossenJN = No,
                                AflossingsVormHuidigLeningdeel = AflossingsVormType.N05_Aflossingsvrij,
                                RenteVastInMndHuidigLeningdeel = 120.Months(),
                                NrHuidigLeningdeel = Rnd.NextText(6, 10),
                                DuurInMndHuidigLeningdeel = 299.Months(),
                                Garantie = GarantieType.N03_geen_garantie,
                                BedragHuidigLeningdeel = Rnd.NextAmount(100_000, 400_000).Round(-3),
                                RestantSaldoHuidigLeningdeel = Rnd.NextAmount(10_000, 40_000).Round(2),
                                RentePctHuidigLeningdeel = 3.53m.Percent(),
                            },
                            new()
                            {
                                BelastingBox = BelastingBoxType.N01_Box_1,
                                AflossenJN = No,
                                AflossingsVormHuidigLeningdeel = AflossingsVormType.N05_Aflossingsvrij,
                                RenteVastInMndHuidigLeningdeel = 120.Months(),
                                NrHuidigLeningdeel = Rnd.NextText(6, 10),
                                DuurInMndHuidigLeningdeel = 360.Months(),
                                Garantie = GarantieType.N03_geen_garantie,
                                BedragHuidigLeningdeel = Rnd.NextAmount(100_000, 400_000).Round(-3),
                                RestantSaldoHuidigLeningdeel = Rnd.NextAmount(10_000, 40_000).Round(2),
                                RentePctHuidigLeningdeel = 3.15m.Percent(),
                                Box1EindDatum = new Date(2049, 12, 01),
                            },
                            new()
                            {
                                BelastingBox = BelastingBoxType.N01_Box_1,
                                AflossenJN = No,
                                AflossingsVormHuidigLeningdeel = AflossingsVormType.N05_Aflossingsvrij,
                                RenteVastInMndHuidigLeningdeel = 120.Months(),
                                NrHuidigLeningdeel = Rnd.NextText(6, 10),
                                DuurInMndHuidigLeningdeel = 360.Months(),
                                Garantie = GarantieType.N03_geen_garantie,
                                BedragHuidigLeningdeel = Rnd.NextAmount(100_000, 400_000).Round(-3),
                                RestantSaldoHuidigLeningdeel = Rnd.NextAmount(10_000, 40_000).Round(2),
                                RentePctHuidigLeningdeel = 3.15m.Percent(),
                                Box1EindDatum = new Date(2036, 12, 01),
                            },
                            new()
                            {
                               BelastingBox = BelastingBoxType.N01_Box_1,
                                AflossenJN = No,
                                AflossingsVormHuidigLeningdeel = AflossingsVormType.N05_Aflossingsvrij,
                                RenteVastInMndHuidigLeningdeel = 120.Months(),
                                NrHuidigLeningdeel = Rnd.NextText(6, 10),
                                DuurInMndHuidigLeningdeel = 360.Months(),
                                Garantie = GarantieType.N03_geen_garantie,
                                BedragHuidigLeningdeel = Rnd.NextAmount(100_000, 400_000).Round(-3),
                                RestantSaldoHuidigLeningdeel = Rnd.NextAmount(10_000, 40_000).Round(2),
                                RentePctHuidigLeningdeel = 3.15m.Percent(),
                                Box1EindDatum = new Date(2031, 12, 01),
                            },
                        ],
                    },
                ],
                GarageJN = No,
            },
        ],
        Hypotheekgevers =
        [
            new()
            {
                RefPartijNAWData = Rnd.NextText(12, 16),
                TelefoonNrPrive = Rnd.NextText(10, 10, "0123456789"),
                TelefoonNrMobiel = Rnd.NextText(10, 10, "0123456789"),
                Emailadres = EmailAddress.Parse("example@qowaiv.org"),
                BurgerlijkeStaat = BurgerlijkeStaatType.N03_Alleenstaand,
                HuwelijkOntbondenJN = No,
                HoofdelijkAansprakelijkJN = Yes,
                AanvragerIsStarterJN = No,
                Eigenwoningreserve = Rnd.NextAmount(500, 10_000).Round(-2),
                FiscaalInwonerVanNederlandJN = Yes,
                StudieleningInventarisatie = StudieleningInventarisatieType.N01_Nee_want_niet_van_toepassing,
                HuidigeWoonsituatie = WoonsituatieType.N03_Koopwoning,
                GeregistreerdeLening =
                [
                    new()
                    {
                        SoortGeregistreerdeLening = Rnd.NextEnum<GeregistreerdeLeningType>(),
                        LeningLopendJN = Yes,
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        MaatschappijOmschr = Rnd.NextText(6, 10),
                        VerplichtingPerJaar = Rnd.NextAmount(500, 10_000).Round(-2),
                        LimietDoorlopendKrediet = Rnd.NextAmount(500, 10_000).Round(-2),
                        IngangsDatum = new Date(2021, 01, 01),
                        AflosBedrag = Rnd.NextAmount(500, 10_000).Round(-2),
                    },
                    new()
                    {
                        SoortGeregistreerdeLening = Rnd.NextEnum<GeregistreerdeLeningType>(),
                        LeningLopendJN = Yes,
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        MaatschappijOmschr = Rnd.NextText(6, 10),
                        VerplichtingPerJaar = Rnd.NextAmount(500, 10_000).Round(-2),
                        OorspronkelijkeLening = Rnd.NextAmount(500, 10_000).Round(-2),
                        IngangsDatum = new Date(2021, 01, 01),
                        EindDatum = new Date(2025, 01, 01),
                    },
                    new()
                    {
                        SoortGeregistreerdeLening = Rnd.NextEnum<GeregistreerdeLeningType>(),
                        LeningLopendJN = Yes,
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        MaatschappijOmschr = Rnd.NextText(6, 10),
                        VerplichtingPerJaar = Rnd.NextAmount(500, 10_000).Round(-2),
                        OorspronkelijkeLening = Rnd.NextAmount(500, 10_000).Round(-2),
                        IngangsDatum = new Date(2021, 01, 01),
                        EindDatum = new Date(2029, 06, 01),
                    },
                    new()
                    {
                        SoortGeregistreerdeLening = Rnd.NextEnum<GeregistreerdeLeningType>(),
                        LeningLopendJN = Yes,
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        MaatschappijOmschr = Rnd.NextText(6, 10),
                        VerplichtingPerJaar = Rnd.NextAmount(500, 10_000).Round(-2),
                        OorspronkelijkeLening = Rnd.NextAmount(500, 10_000).Round(-2),
                        IngangsDatum = new Date(2021, 01, 01),
                        EindDatum = new Date(2029, 06, 01),
                    },
                    new()
                    {
                        SoortGeregistreerdeLening = Rnd.NextEnum<GeregistreerdeLeningType>(),
                        LeningLopendJN = Yes,
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        MaatschappijOmschr = Rnd.NextText(6, 10),
                        VerplichtingPerJaar = Rnd.NextAmount(500, 10_000).Round(-2),
                        OorspronkelijkeLening = Rnd.NextAmount(500, 10_000).Round(-2),
                        IngangsDatum = new Date(2021, 01, 01),
                        EindDatum = new Date(2029, 06, 01),
                    },
                    new()
                    {
                        SoortGeregistreerdeLening =  Rnd.NextEnum<GeregistreerdeLeningType>(),
                        LeningLopendJN = Yes,
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        MaatschappijOmschr = Rnd.NextText(6, 10),
                        VerplichtingPerJaar = Rnd.NextAmount(500, 10_000).Round(-2),
                        OorspronkelijkeLening = Rnd.NextAmount(500, 10_000).Round(-2),
                        IngangsDatum = new Date(2021, 01, 01),
                        EindDatum = new Date(2029, 06, 01),
                    },
                    new()
                    {
                        SoortGeregistreerdeLening = Rnd.NextEnum<GeregistreerdeLeningType>(),
                        LeningLopendJN = Yes,
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        MaatschappijOmschr = Rnd.NextText(6, 10),
                        VerplichtingPerJaar = Rnd.NextAmount(500, 10_000).Round(-2),
                        OorspronkelijkeLening = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                        IngangsDatum = new Date(2017, 01, 01),
                        EindDatum = new Date(2025, 01, 01),
                    },
                ],
                Identificatie = new() { LegitimatieGeslacht = Rnd.NextEnum<LegitimatieGeslachtType>() },
            },
        ],
        PartijNAWData =
        [
            new()
            {
                Id = Rnd.NextText(12, 16),
                SoortPartij = SoortPartijType.N01_Natuurlijk_persoon,
                VoorNamen = Rnd.NextText(4, 16),
                GeboorteAchternaam = Rnd.NextText(4, 16),
                Nationaliteit = Country.NL,
                VoorLetters = Rnd.NextText(1, 3),
                GeboorteDatum = new Date(1980, 05, 20),
                StraatNaam = Rnd.NextText(4, 16),
                HuisNr = 23,
                Postcode = PostalCode.Parse("3456XX"),
                PlaatsNaam = Rnd.NextText(4, 16),
                Land = Country.NL,
            },
            new()
            {
                Id = Rnd.NextText(12, 16),
                SoortPartij = SoortPartijType.N01_Natuurlijk_persoon,
                VoorNamen = Rnd.NextText(4, 16),
                GeboorteAchternaam = Rnd.NextText(4, 16),
                Nationaliteit = Country.NL,
                VoorLetters = Rnd.NextText(1, 3),
                GeboorteDatum = new Date(1985, 05, 20),
                StraatNaam = Rnd.NextText(4, 16),
                HuisNr = 23,
                Postcode = PostalCode.Parse("3456XX"),
                PlaatsNaam = Rnd.NextText(4, 16),
                Land = Country.NL,
            },
            new()
            {
                Id = Rnd.NextText(4, 8),
                SoortPartij = SoortPartijType.N02_Rechtspersoon,
                VoorNamen = Rnd.NextText(4, 16),
                GeboorteAchternaam = Rnd.NextText(4, 16),
                Nationaliteit = Country.NL,
                VoorLetters = Rnd.NextText(1, 3),
                GeboorteDatum = new Date(1985, 05, 20),
                StraatNaam = Rnd.NextText(4, 16),
                HuisNr = 23,
                Postcode = PostalCode.Parse("3456XX"),
                PlaatsNaam = Rnd.NextText(4, 16),
                Land = Country.NL,
            },
        ],
        TussenPersoon = new()
        {
            RefContactPersoonData = Rnd.NextText(4, 8),
            BedrijfsNaam = Rnd.NextText(10, 10),
            TussenpersoonNr = Rnd.NextText(10, 10),
            TelefoonNrWerk = Rnd.NextText(10, 10, "0123465789"),
            AFMRegistratieNr = Rnd.NextText(4, 6, "0123465789"),
            InitieelPakket = Rnd.NextText(15, 19),
        },
        Object = new()
        {
            ObjectSoort = ObjectSoort.N06_Tussenwoning,
            GarageJN = No,
            RecreatieveBewoningJN = No,
            SoortBouw = SoortBouwType.N01_Bestaande_bouw,
            BestaandeBouw = new()
            {
                Adres = new()
                {
                    StraatNaam = Rnd.NextText(4, 16),
                    HuisNr = Rnd.Next(1, 200),
                    PlaatsNaam = Rnd.NextText(5, 10),
                    Land = Country.NL,
                    Postcode = PostalCode.Parse("9999ZZ"),
                },
                Koopsom = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                WOZWaarde = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                RoerendeZaken = Rnd.NextAmount(500, 10_000).Round(-2),
                KostenKoperJN = Yes,
                BouwJaar = 1930.CE(),
                VerbouwingJN = No,
            },
            EigenBewoningJN = Yes,
            CodeVerhuur = VerhuurType.N01_geen_verhuur,
            ErfpachtJN = No,
            AppartementsrechtJN = No,
            HoofdVerblijfJN = Yes,
            TaxatieAanwezigJN = No,
            KostenTaxatie = Rnd.NextAmount(500, 10_000).Round(-2),
            MarktWaarde = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
            AchterstalligOnderhoud = Rnd.NextAmount(500, 10_000).Round(-2),
            KostenLeveringsAkteSpec = Rnd.NextAmount(500, 10_000).Round(-2),
            MakelaarsKostenSpec = Rnd.NextAmount(500, 10_000).Round(-2),
            OverdrachtsBelastingSpec = Rnd.NextAmount(500, 10_000).Round(-2),
            VerkoopOnderVoorwaardenJN = No,
            EnergieKlasse = EnergieKlasseType.N14_Aplusplusplusplus_EP_garantie,
            EnergieklasseAfgifteDatum = new Date(2025, 06, 01),
            KostenBouwkundigeKeuring = Rnd.NextAmount(500, 10_000).Round(-2),
            PremieOpstalverzekeringPerJaar = Rnd.NextAmount(500, 10_000).Round(-2),
        },
        Lening = new()
        {
            SoortAdvies = AdviesType.N01_Execution_only,
            HypotheekBedrag = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
            HypothecaireInschrijving = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
            Financier = Rnd.NextEnum<MaatschappijType>(),
            Regeling = RegelingType.N01_eerste_hypotheek_nieuw,
            RangOrde = 1,
            BestaandeHypotheekNr = Rnd.NextText(5, 9),
            CodeLeningMij = CodeLeningMij.AA010_ABN_AMRO_Budget_Hypotheek,
            PasseerDatum = new Date(2025, 08, 01),
            IngebrachtEigenMiddelen = Rnd.NextAmount(500, 10_000).Round(-2),
            BespreekZaakJN = No,
            BetalingsmethodeAdvieskosten = AdvieskostenVormType.N02_Meefinancieren_in_de_hypotheek,
            NettoAdvieskosten = Rnd.NextAmount(500, 10_000).Round(-2),
            Afhandelingskosten = Rnd.NextAmount(500, 10_000).Round(-2),
            NHGJN = No,
            MaatwerkOplossingJN = No,
            KlantGeenAdviesJN = Yes,
            HypotheekAkteKostenSpec = Rnd.NextAmount(500, 10_000).Round(-2),
            AankoopWoningJN = Yes,
            Leningdelen =
            [
                new()
                {
                    CodeLeningDeel = CodeLeningDeel.N1_Nieuw,
                    BelastingBox = BelastingBoxType.N01_Box_1,
                    ProductNaam = Rnd.NextText(8, 12),
                    VasteEindDtLeningdeelJN = No,
                    DuurInMnd = 360.Months(),
                    LeningDeelBedrag = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                    AflossingsVorm = AflossingsVormType.N01_Annuiteit,
                    RenteAfspraak = RenteAfspraakType.N01_rentevast,
                    RenteVastInMnd = 120.Months(),
                    RenteBedenkTijd = RenteBedenktijdType.N01_geen,
                    RenteBedenkTijdInMnd = 0.Months(),
                    BetalingsTermijn = BetalingsTermijnType.N01_per_maand,
                    BetalingAchterafJN = Yes,
                    RentePct = 3.80m.Percent(),
                    Box1EindDatum = new Date(2055, 08, 01),
                    FiscaalRegime = FiscaleRegimeType.N02_Vanaf_1_1_2013,
                },
                new()
                {
                    CodeLeningDeel = CodeLeningDeel.N1_Nieuw,
                    BelastingBox = BelastingBoxType.N01_Box_1,
                    ProductNaam = Rnd.NextText(7, 11),
                    VasteEindDtLeningdeelJN = Yes,
                    EindDatum = new Date(2050, 02, 01),
                    LeningDeelBedrag = Rnd.NextAmount(400_000, 1_500_000).Round(-3),
                    AflossingsVorm = AflossingsVormType.N05_Aflossingsvrij,
                    RenteAfspraak = RenteAfspraakType.N01_rentevast,
                    RenteVastInMnd = 120.Months(),
                    RenteBedenkTijd = RenteBedenktijdType.N01_geen,
                    RenteBedenkTijdInMnd = 0.Months(),
                    BetalingsTermijn = BetalingsTermijnType.N01_per_maand,
                    BetalingAchterafJN = Yes,
                    RentePct = 4.05m.Percent(),
                    Box1EindDatum = new Date(2049, 12, 01),
                    FiscaalRegime = FiscaleRegimeType.N02_Vanaf_1_1_2013,
                },
                new()
                {
                    CodeLeningDeel = CodeLeningDeel.N1_Nieuw,
                    BelastingBox = BelastingBoxType.N01_Box_1,
                    ProductNaam = Rnd.NextText(13, 17),
                    VasteEindDtLeningdeelJN = No,
                    DuurInMnd = 360.Months(),
                    LeningDeelBedrag = Rnd.NextAmount(500, 10_000).Round(-2),
                    AflossingsVorm = AflossingsVormType.N03_Levensverzekering,
                    RenteAfspraak = RenteAfspraakType.N01_rentevast,
                    RenteVastInMnd = 120.Months(),
                    RenteBedenkTijd = RenteBedenktijdType.N01_geen,
                    RenteBedenkTijdInMnd = 0.Months(),
                    BetalingsTermijn = BetalingsTermijnType.N01_per_maand,
                    BetalingAchterafJN = Yes,
                    RentePct = 4.05m.Percent(),
                    Box1EindDatum = new Date(2055, 08, 01),
                    FiscaalRegime = FiscaleRegimeType.N01_Voor_1_1_2013,
                    FinancieleDekking = new()
                    {
                        CodeFinancieleDekking = CodeFinancieleDekking.N01_levensverzekering,
                        FiscaalGeruislozeVoortzettingJN = No,
                        DuurInMnd = 48.Months(),
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        PolisLopendJN = Yes,
                        MaatschappijPolisLopend = Rnd.NextEnum<MaatschappijType>(),
                        PolisNr = Rnd.NextText(7, 11),
                        PolisAfkoopWaarde = Rnd.NextAmount(500, 10_000).Round(-2),
                        PolisOmzettingJN = No,
                        VerpandJN = Yes,
                        PremieAfspraken =
                        [
                            new()
                            {
                                SoortPremie = PremieType.N03_Premie_totaal_normaal,
                                DuurInMnd = 42.Months(),
                                PremieBedrag = Rnd.NextAmount(500, 10_000).Round(-2),
                                BetalingsTermijn = BetalingsTermijnType.N01_per_maand,
                                RefDebiteurNAWData = Rnd.NextText(12, 16),
                            },
                        ],
                        Verzekerden =
                        [
                            new()
                            {
                                RefPartijNAWData = Rnd.NextText(12, 16),
                                BurgerlijkeStaat = BurgerlijkeStaatType.N03_Alleenstaand,
                                RokerJN = No,
                            },
                        ],
                        VerzekeringNemers =
                        [
                            new() { RefPartijNAWData = Rnd.NextText(12, 16) },
                        ],
                        VerzekerdeBedragen =
                        [
                            new()
                            {
                                SoortVerzekerdKap = SoortVerzekerdKapType.N02_Bedrag_bij_leven_expiratie_prognosekapitaal,
                                VerzekerdKap = Rnd.NextAmount(500, 10_000).Round(-2),
                            },
                        ],
                    },
                },
                new()
                {
                    CodeLeningDeel = CodeLeningDeel.N1_Nieuw,
                    BelastingBox = BelastingBoxType.N01_Box_1,
                    ProductNaam = Rnd.NextText(18, 22),
                    VasteEindDtLeningdeelJN = No,
                    DuurInMnd = 360.Months(),
                    LeningDeelBedrag = Rnd.NextAmount(500, 10_000).Round(-2),
                    AflossingsVorm = AflossingsVormType.N03_Levensverzekering,
                    RenteAfspraak = RenteAfspraakType.N01_rentevast,
                    RenteVastInMnd = 120.Months(),
                    RenteBedenkTijd = RenteBedenktijdType.N01_geen,
                    RenteBedenkTijdInMnd = 0.Months(),
                    BetalingsTermijn = BetalingsTermijnType.N01_per_maand,
                    BetalingAchterafJN = Yes,
                    RentePct = 4.05m.Percent(),
                    Box1EindDatum = new Date(2055, 08, 01),
                    FiscaalRegime = FiscaleRegimeType.N01_Voor_1_1_2013,
                    FinancieleDekking = new()
                    {
                        CodeFinancieleDekking = CodeFinancieleDekking.N01_levensverzekering,
                        FiscaalGeruislozeVoortzettingJN = No,
                        DuurInMnd = 48.Months(),
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        PolisLopendJN = Yes,
                        MaatschappijPolisLopend = Rnd.NextEnum<MaatschappijType>(),
                        PolisNr = Rnd.NextText(6, 10),
                        PolisAfkoopWaarde = Rnd.NextAmount(500, 10_000).Round(-2),
                        PolisOmzettingJN = No,
                        VerpandJN = Yes,
                        PremieAfspraken =
                        [
                            new()
                            {
                                SoortPremie = PremieType.N03_Premie_totaal_normaal,
                                DuurInMnd = 42.Months(),
                                PremieBedrag = Rnd.NextAmount(500, 10_000).Round(-2),
                                BetalingsTermijn = BetalingsTermijnType.N01_per_maand,
                                RefDebiteurNAWData = Rnd.NextText(12, 16),
                            },
                        ],
                        Verzekerden =
                        [
                            new()
                            {
                                RefPartijNAWData = Rnd.NextText(12, 16),
                                BurgerlijkeStaat = BurgerlijkeStaatType.N03_Alleenstaand,
                                RokerJN = No,
                            },
                        ],
                        VerzekeringNemers =
                        [
                            new() { RefPartijNAWData = Rnd.NextText(12, 16) },
                            new() { RefPartijNAWData = Rnd.NextText(12, 16) },
                        ],
                        VerzekerdeBedragen =
                        [
                            new()
                            {
                                SoortVerzekerdKap = SoortVerzekerdKapType.N02_Bedrag_bij_leven_expiratie_prognosekapitaal,
                                VerzekerdKap = Rnd.NextAmount(500, 10_000).Round(-2),
                            },
                        ],
                    },
                },
                new()
                {
                    CodeLeningDeel = CodeLeningDeel.N1_Nieuw,
                    BelastingBox = BelastingBoxType.N01_Box_1,
                    ProductNaam = Rnd.NextText(15, 19),
                    VasteEindDtLeningdeelJN = No,
                    DuurInMnd = 360.Months(),
                    LeningDeelBedrag = Rnd.NextAmount(500, 10_000).Round(-2),
                    AflossingsVorm = AflossingsVormType.N03_Levensverzekering,
                    RenteAfspraak = RenteAfspraakType.N01_rentevast,
                    RenteVastInMnd = 120.Months(),
                    RenteBedenkTijd = RenteBedenktijdType.N01_geen,
                    RenteBedenkTijdInMnd = 0.Months(),
                    BetalingsTermijn = BetalingsTermijnType.N01_per_maand,
                    BetalingAchterafJN = Yes,
                    RentePct = 4.05m.Percent(),
                    Box1EindDatum = new Date(2055, 08, 01),
                    FiscaalRegime = FiscaleRegimeType.N01_Voor_1_1_2013,
                    FinancieleDekking = new()
                    {
                        CodeFinancieleDekking = CodeFinancieleDekking.N01_levensverzekering,
                        FiscaalGeruislozeVoortzettingJN = No,
                        DuurInMnd = 48.Months(),
                        Maatschappij = Rnd.NextEnum<MaatschappijType>(),
                        PolisLopendJN = Yes,
                        MaatschappijPolisLopend = Rnd.NextEnum<MaatschappijType>(),
                        PolisNr = Rnd.NextText(6, 10),
                        PolisAfkoopWaarde = Rnd.NextAmount(500, 10_000).Round(-2),
                        PolisOmzettingJN = No,
                        VerpandJN = Yes,
                        PremieAfspraken =
                        [
                            new()
                            {
                                SoortPremie = PremieType.N03_Premie_totaal_normaal,
                                DuurInMnd = 42.Months(),
                                PremieBedrag = Rnd.NextAmount(500, 10_000).Round(-2),
                                BetalingsTermijn = BetalingsTermijnType.N01_per_maand,
                                RefDebiteurNAWData = Rnd.NextText(12, 16),
                            },
                        ],
                        Verzekerden =
                        [
                            new()
                            {
                                RefPartijNAWData = Rnd.NextText(12, 16),
                                BurgerlijkeStaat = BurgerlijkeStaatType.N03_Alleenstaand,
                                RokerJN = No,
                            },
                        ],
                        VerzekeringNemers =
                        [
                            new() { RefPartijNAWData = Rnd.NextText(12, 16) },
                        ],
                        VerzekerdeBedragen =
                        [
                            new()
                            {
                                SoortVerzekerdKap = SoortVerzekerdKapType.N02_Bedrag_bij_leven_expiratie_prognosekapitaal,
                                VerzekerdKap = Rnd.NextAmount(500, 10_000).Round(-2),
                            },
                        ],
                    },
                },
            ],
            HypotheekOpties =
            [
                new() { CodeHypotheekOptiesMij = CodeHypotheekOptiesMij.AA001_Huisbankierkorting },
            ],
        },
    };

    public static readonly MersenneTwister Rnd = new(42);

    extension(Random rnd)
    {
        public string NextText(int minLength, int maxLength, string chars= "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz")
        {
            var length = rnd.Next(minLength, maxLength + 1);
            var sb = new StringBuilder();
            for (var i = 0; i < length; i++)
            {
                sb.Append(chars[rnd.Next(chars.Length)]);
            }
            return sb.ToString();
        }

        public Amount NextAmount(decimal minValue, decimal maxValue)
        {
            var amount = rnd.NextDecimal() * (maxValue - minValue) + minValue;
            return amount.Amount();
        }

        public T NextEnum<T>() where T: struct, Enum
        {
            var values = Enum.GetValues<T>();
            return values[rnd.Next(1, values.Length)];
        }
    }
}
