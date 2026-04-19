using System;
using System.Collections.Generic;
using System.Linq;
using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    /// <summary>
    /// Zadanie: Wyszukaj wszystkich studentów mieszkających w Warsaw.
    /// Zwróć numer indeksu, pełne imię i nazwisko oraz miasto.
    /// </summary>
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci
            .Where(s => s.Miasto == "Warsaw")
            .Select(s => $"{s.NumerIndeksu} - {s.Imie} {s.Nazwisko} ({s.Miasto})");
    }

    /// <summary>
    /// Zadanie: Przygotuj listę adresów e-mail wszystkich studentów.
    /// Użyj projekcji, tak aby w wyniku nie zwracać całych obiektów.
    /// </summary>
    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Email);
    }

    /// <summary>
    /// Zadanie: Posortuj studentów alfabetycznie po nazwisku, a następnie po imieniu.
    /// Zwróć numer indeksu i pełne imię i nazwisko.
    /// </summary>
    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(s => s.Nazwisko)
            .ThenBy(s => s.Imie)
            .Select(s => $"{s.NumerIndeksu} - {s.Imie} {s.Nazwisko}");
    }

    /// <summary>
    /// Zadanie: Znajdź pierwszy przedmiot z kategorii Analytics.
    /// Jeżeli taki przedmiot nie istnieje, zwróć komunikat tekstowy.
    /// </summary>
    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiot = DaneUczelni.Przedmioty
            .FirstOrDefault(p => p.Kategoria == "Analytics");

        if (przedmiot != null)
            yield return $"{przedmiot.Nazwa} (Start: {przedmiot.DataStartu:yyyy-MM-dd})";
        else
            yield return "Brak przedmiotu z kategorii Analytics.";
    }

    /// <summary>
    /// Zadanie: Sprawdź, czy w danych istnieje przynajmniej jeden nieaktywny zapis.
    /// Zwróć jedno zdanie z odpowiedzią True/False albo Tak/Nie.
    /// </summary>
    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        bool istniejeNieaktywny = DaneUczelni.Zapisy.Any(z => !z.CzyAktywny);
        yield return istniejeNieaktywny ? "Tak, istnieje nieaktywny zapis." : "Nie, wszystkie zapisy są aktywne.";
    }

    /// <summary>
    /// Zadanie: Sprawdź, czy każdy prowadzący ma uzupełnioną nazwę katedry.
    /// Warto użyć metody, która weryfikuje warunek dla całej kolekcji.
    /// </summary>
    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        bool wszyscyMajaKatedre = DaneUczelni.Prowadzacy.All(p => !string.IsNullOrWhiteSpace(p.Katedra));
        yield return wszyscyMajaKatedre ? "Tak, każdy ma przypisaną katedrę." : "Nie, brakuje przypisań do katedr.";
    }

    /// <summary>
    /// Zadanie: Policz, ile aktywnych zapisów znajduje się w systemie.
    /// </summary>
    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        int liczba = DaneUczelni.Zapisy.Count(z => z.CzyAktywny);
        yield return $"Liczba aktywnych zapisów: {liczba}";
    }

    /// <summary>
    /// Zadanie: Pobierz listę unikalnych miast studentów i posortuj ją rosnąco.
    /// </summary>
    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(s => s.Miasto)
            .Distinct()
            .OrderBy(miasto => miasto);
    }

    /// <summary>
    /// Zadanie: Zwróć trzy najnowsze zapisy na przedmioty.
    /// W wyniku pokaż datę zapisu, identyfikator studenta i identyfikator przedmiotu.
    /// </summary>
    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(z => z.DataZapisu)
            .Take(3)
            .Select(z => $"Data: {z.DataZapisu:yyyy-MM-dd}, Student ID: {z.StudentId}, Przedmiot ID: {z.PrzedmiotId}");
    }

    /// <summary>
    /// Zadanie: Zaimplementuj prostą paginację dla listy przedmiotów.
    /// Załóż stronę o rozmiarze 2 i zwróć drugą stronę danych.
    /// </summary>
    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        int rozmiarStrony = 2;
        int numerStrony = 2;

        return DaneUczelni.Przedmioty
            .OrderBy(p => p.Nazwa)
            .Skip((numerStrony - 1) * rozmiarStrony)
            .Take(rozmiarStrony)
            .Select(p => $"{p.Nazwa} (Kategoria: {p.Kategoria})");
    }

    /// <summary>
    /// Zadanie: Połącz studentów z zapisami po StudentId.
    /// Zwróć pełne imię i nazwisko studenta oraz datę zapisu.
    /// </summary>
    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci
            .Join(DaneUczelni.Zapisy,
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => $"{student.Imie} {student.Nazwisko} - Zapisano: {zapis.DataZapisu:yyyy-MM-dd}");
    }

    /// <summary>
    /// Zadanie: Przygotuj wszystkie pary student-przedmiot na podstawie zapisów.
    /// Użyj podejścia, które pozwoli spłaszczyć dane do jednej sekwencji wyników.
    /// </summary>
    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Studenci
            .SelectMany(
                student => DaneUczelni.Zapisy.Where(zapis => zapis.StudentId == student.Id),
                (student, zapis) => new { Student = student, Zapis = zapis }
            )
            .Join(DaneUczelni.Przedmioty,
                sz => sz.Zapis.PrzedmiotId,
                przedmiot => przedmiot.Id,
                (sz, przedmiot) => $"{sz.Student.Imie} {sz.Student.Nazwisko} -> {przedmiot.Nazwa}");
    }

    /// <summary>
    /// Zadanie: Pogrupuj zapisy według przedmiotu i zwróć nazwę przedmiotu oraz liczbę zapisów.
    /// </summary>
    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .Join(DaneUczelni.Przedmioty, 
                  z => z.PrzedmiotId, 
                  p => p.Id, 
                  (z, p) => p.Nazwa)
            .GroupBy(nazwaPrzedmiotu => nazwaPrzedmiotu)
            .Select(grupa => $"Przedmiot: {grupa.Key}, Liczba zapisów: {grupa.Count()}");
    }

    /// <summary>
    /// Zadanie: Oblicz średnią ocenę końcową dla każdego przedmiotu.
    /// Pomiń rekordy, w których ocena końcowa ma wartość null.
    /// </summary>
    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Where(z => z.OcenaKoncowa.HasValue)
            .Join(DaneUczelni.Przedmioty,
                  z => z.PrzedmiotId,
                  p => p.Id,
                  (z, p) => new { p.Nazwa, Ocena = z.OcenaKoncowa.Value })
            .GroupBy(x => x.Nazwa)
            .Select(grupa => $"{grupa.Key} - Średnia ocena: {grupa.Average(g => g.Ocena):F2}");
    }

    /// <summary>
    /// Zadanie: Dla każdego prowadzącego policz liczbę przypisanych przedmiotów.
    /// W wyniku zwróć pełne imię i nazwisko oraz liczbę przedmiotów.
    /// </summary>
    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(DaneUczelni.Przedmioty,
                       pr => pr.Id,
                       p => p.ProwadzacyId,
                       (pr, przedmioty) => $"{pr.Imie} {pr.Nazwisko} - Przypisane przedmioty: {przedmioty.Count()}");
    }

    /// <summary>
    /// Zadanie: Dla każdego studenta znajdź jego najwyższą ocenę końcową.
    /// Pomiń studentów, którzy nie mają jeszcze żadnej oceny.
    /// </summary>
    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Studenci
            .Join(DaneUczelni.Zapisy.Where(z => z.OcenaKoncowa.HasValue),
                  s => s.Id,
                  z => z.StudentId,
                  (s, z) => new { s.Imie, s.Nazwisko, Ocena = z.OcenaKoncowa.Value })
            .GroupBy(x => new { x.Imie, x.Nazwisko })
            .Select(grupa => $"{grupa.Key.Imie} {grupa.Key.Nazwisko} - Najwyższa ocena: {grupa.Max(g => g.Ocena)}");
    }

    /// <summary>
    /// Wyzwanie: Znajdź studentów, którzy mają więcej niż jeden aktywny zapis.
    /// Zwróć pełne imię i nazwisko oraz liczbę aktywnych przedmiotów.
    /// </summary>
    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return DaneUczelni.Studenci
            .Join(DaneUczelni.Zapisy.Where(z => z.CzyAktywny),
                  s => s.Id,
                  z => z.StudentId,
                  (s, z) => new { s.Imie, s.Nazwisko })
            .GroupBy(x => new { x.Imie, x.Nazwisko })
            .Where(grupa => grupa.Count() > 1)
            .Select(grupa => $"{grupa.Key.Imie} {grupa.Key.Nazwisko} - Liczba aktywnych przedmiotów: {grupa.Count()}");
    }

    /// <summary>
    /// Wyzwanie: Wypisz przedmioty startujące w kwietniu 2026, dla których żaden zapis nie ma jeszcze oceny końcowej.
    /// </summary>
    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty
            .Where(p => p.DataStartu.Year == 2026 && p.DataStartu.Month == 4)
            .GroupJoin(DaneUczelni.Zapisy,
                       p => p.Id,
                       z => z.PrzedmiotId,
                       (przedmiot, zapisy) => new { Przedmiot = przedmiot, Zapisy = zapisy })
            .Where(x => x.Zapisy.All(z => !z.OcenaKoncowa.HasValue))
            .Select(x => x.Przedmiot.Nazwa);
    }

    /// <summary>
    /// Wyzwanie: Oblicz średnią ocen końcowych dla każdego prowadzącego na podstawie wszystkich jego przedmiotów.
    /// Pomiń brakujące oceny, ale pozostaw samych prowadzących w wyniku.
    /// </summary>
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty.Join(DaneUczelni.Zapisy.Where(z => z.OcenaKoncowa.HasValue),
                                            p => p.Id,
                                            z => z.PrzedmiotId,
                                            (p, z) => new { p.ProwadzacyId, Ocena = z.OcenaKoncowa.Value }),
                pr => pr.Id,
                pz => pz.ProwadzacyId,
                (pr, oceny) => new { pr.Imie, pr.Nazwisko, Oceny = oceny }
            )
            .Where(x => x.Oceny.Any())
            .Select(x => $"{x.Imie} {x.Nazwisko} - Średnia ze wszystkich przedmiotów: {x.Oceny.Average(o => o.Ocena):F2}");
    }

    /// <summary>
    /// Wyzwanie: Pokaż miasta studentów oraz liczbę aktywnych zapisów wykonanych przez studentów z danego miasta.
    /// Posortuj wynik malejąco po liczbie aktywnych zapisów.
    /// </summary>
    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        return DaneUczelni.Studenci
            .Join(DaneUczelni.Zapisy.Where(z => z.CzyAktywny),
                  s => s.Id,
                  z => z.StudentId,
                  (s, z) => s.Miasto)
            .GroupBy(miasto => miasto)
            .OrderByDescending(grupa => grupa.Count())
            .Select(grupa => $"{grupa.Key} - Liczba aktywnych zapisów: {grupa.Count()}");
    }
}