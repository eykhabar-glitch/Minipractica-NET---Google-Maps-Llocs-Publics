using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

public static class Seed
{
    public static void Aplicar(ModelBuilder mb)
    {
        mb.Entity<Zona>().HasData(
            new Zona { IdZona = 1, Nom = "Catalunya", Tipus = TipusZona.PAIS, IdZonaPare = null },
            new Zona { IdZona = 2, Nom = "Vallès Occidental", Tipus = TipusZona.COMARCA, IdZonaPare = 1 },
            new Zona { IdZona = 3, Nom = "Sabadell", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },
            new Zona { IdZona = 4, Nom = "Terrassa", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },
            new Zona { IdZona = 5, Nom = "Centre", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 6, Nom = "Can Rull", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 7, Nom = "La Creu Alta", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 8, Nom = "Centre", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 9, Nom = "Sant Pere", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 10, Nom = "Can Palet", Tipus = TipusZona.BARRI, IdZonaPare = 4 }
        );




        mb.Entity<Usuari>().HasData(
            new Usuari
            {
                UsuariID = 1,
                NomUsuari = "yassine",
                Email = "e.yKhabar@ies-sabadell.cat",
                DataRegistre = new DateTime(2026, 10, 1, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                UsuariID = 2,
                NomUsuari = "sara",
                Email = "sara@cmaps.com",
                DataRegistre = new DateTime(2026, 10, 2, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                UsuariID = 3,
                NomUsuari = "marc",
                Email = "marc@cmaps.com",
                DataRegistre = new DateTime(2026, 10, 3, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                UsuariID = 4,
                NomUsuari = "lina",
                Email = "lina@cmaps.com",
                DataRegistre = new DateTime(2026, 10, 4, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            },
            new Usuari
            {
                UsuariID = 5,
                NomUsuari = "omar",
                Email = "omar@cmaps.com",
                DataRegistre = new DateTime(2026, 10, 5, 10, 0, 0, DateTimeKind.Utc),
                Karma = 6
            }
        );





        mb.Entity<LlocPublic>().HasData(
            new LlocPublic
            {
                LlocID = 1,
                Nom = "Lavabo public Parc Catalunya",
                Adreca = "Parc de Catalunya, Sabadell",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = true,
                Unisex = true,
                Horari = "09:00 - 20:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 10, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 5,
                IdCreador = 1,
                Latitud = 41.5435,
                Longitud = 2.1095
            },
            new LlocPublic
            {
                LlocID = 2,
                Nom = "Lavabo public Centre",
                Adreca = "Centre, Sabadell",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = false,
                Preu = 0.50m,
                Accessible = false,
                TeCanviador = false,
                Unisex = false,
                Horari = "08:00 - 21:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 11, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 5,
                IdCreador = 2,
                Latitud = 41.5460,
                Longitud = 2.1080
            },
            new LlocPublic
            {
                LlocID = 3,
                Nom = "Lavabo Parc Vallparadis",
                Adreca = "Parc de Vallparadis, Terrassa",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "10:00 - 19:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 12, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 8,
                IdCreador = 3,
                Latitud = 41.5590,
                Longitud = 2.0170
            },
            new LlocPublic
            {
                LlocID = 4,
                Nom = "Lavabo Estacio Sabadell Centre",
                Adreca = "Estacio Sabadell Centre, Sabadell",
                Tipus = TipusLloc.ESTACIO,
                EsGratuit = false,
                Preu = 1.00m,
                Accessible = false,
                TeCanviador = false,
                Unisex = false,
                Horari = "06:00 - 23:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 13, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 5,
                IdCreador = 4,
                Latitud = 41.5380,
                Longitud = 2.1090
            },
            new LlocPublic
            {
                LlocID = 5,
                Nom = "Lavabo public Can Rull",
                Adreca = "Can Rull, Sabadell",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = false,
                TeCanviador = false,
                Unisex = true,
                Horari = "09:00 - 18:00",
                Estat = Estat.PENDENT_REVISIO,
                DataAlta = new DateTime(2026, 10, 14, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 6,
                IdCreador = 5,
                Latitud = 41.5350,
                Longitud = 2.0800
            },
            new LlocPublic
            {
                LlocID = 6,
                Nom = "Lavabo La Creu Alta",
                Adreca = "La Creu Alta, Sabadell",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "08:00 - 20:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 15, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 7,
                IdCreador = 1,
                Latitud = 41.5510,
                Longitud = 2.1050
            },
            new LlocPublic
            {
                LlocID = 7,
                Nom = "Lavabo Estacio Terrassa",
                Adreca = "Estacio Terrassa, Terrassa",
                Tipus = TipusLloc.ESTACIO,
                EsGratuit = false,
                Preu = 0.50m,
                Accessible = true,
                TeCanviador = true,
                Unisex = false,
                Horari = "06:00 - 23:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 16, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 8,
                IdCreador = 2,
                Latitud = 41.5630,
                Longitud = 2.0100
            },
            new LlocPublic
            {
                LlocID = 8,
                Nom = "Lavabo Sant Pere",
                Adreca = "Sant Pere, Terrassa",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "09:00 - 19:00",
                Estat = Estat.TANCAT,
                DataAlta = new DateTime(2026, 10, 17, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 9,
                IdCreador = 3,
                Latitud = 41.5700,
                Longitud = 2.0200
            },
            new LlocPublic
            {
                LlocID = 9,
                Nom = "Lavabo Can Palet",
                Adreca = "Can Palet, Terrassa",
                Tipus = TipusLloc.LAVABO,
                EsGratuit = true,
                Preu = 0,
                Accessible = false,
                TeCanviador = true,
                Unisex = false,
                Horari = "08:00 - 18:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 18, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 10,
                IdCreador = 4,
                Latitud = 41.5520,
                Longitud = 2.0230
            },
            new LlocPublic
            {
                LlocID = 10,
                Nom = "Lavabo public Sabadell",
                Adreca = "Sabadell, Catalunya",
                Tipus = TipusLloc.PUBLIC,
                EsGratuit = true,
                Preu = 0,
                Accessible = true,
                TeCanviador = false,
                Unisex = true,
                Horari = "10:00 - 20:00",
                Estat = Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 19, 10, 0, 0, DateTimeKind.Utc),
                ZonaId = 3,
                IdCreador = 5,
                Latitud = 41.5480,
                Longitud = 2.1070
            }
        );

        mb.Entity<Ressenya>().HasData(
            new Ressenya
            {
                IdRessenya = 1,
                LlocId = 1,
                UsuariID = 2,
                Neteja = 5,
                Olor = 4,
                Privacitat = 4,
                Comentari = "El lavabo esta net i ben situat",
                Data = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 2,
                LlocId = 1,
                UsuariID = 3,
                Neteja = 4,
                Olor = 4,
                Privacitat = 5,
                Comentari = "Bon servei i facil d'utilitzar",
                Data = new DateTime(2026, 10, 21, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 3,
                LlocId = 1,
                UsuariID = 4,
                Neteja = 5,
                Olor = 5,
                Privacitat = 4,
                Comentari = "Molt bona experiencia.",
                Data = new DateTime(2026, 10, 22, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 4,
                LlocId = 1,
                UsuariID = 5,
                Neteja = 3,
                Olor = 3,
                Privacitat = 4,
                Comentari = "Correcte, pero podria estar mes net",
                Data = new DateTime(2026, 10, 23, 10, 0, 0, DateTimeKind.Utc)
            },

            new Ressenya
            {
                IdRessenya = 5,
                LlocId = 2,
                UsuariID = 1,
                Neteja = 3,
                Olor = 3,
                Privacitat = 2,
                Comentari = "El preu es una mica elevat.",
                Data = new DateTime(2026, 10, 24, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 6,
                LlocId = 2,
                UsuariID = 3,
                Neteja = 4,
                Olor = 3,
                Privacitat = 3,
                Comentari = "Esta be per una emergencia.",
                Data = new DateTime(2026, 10, 25, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 7,
                LlocId = 2,
                UsuariID = 4,
                Neteja = 2,
                Olor = 2,
                Privacitat = 3,
                Comentari = "No estava gaire net.",
                Data = new DateTime(2026, 10, 26, 10, 0, 0, DateTimeKind.Utc)
            },

            new Ressenya
            {
                IdRessenya = 8,
                LlocId = 3,
                UsuariID = 1,
                Neteja = 5,
                Olor = 5,
                Privacitat = 4,
                Comentari = "Un lloc molt agradable.",
                Data = new DateTime(2026, 10, 27, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 9,
                LlocId = 3,
                UsuariID = 2,
                Neteja = 4,
                Olor = 4,
                Privacitat = 4,
                Comentari = "Bon manteniment.",
                Data = new DateTime(2026, 10, 28, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 10,
                LlocId = 3,
                UsuariID = 5,
                Neteja = 5,
                Olor = 4,
                Privacitat = 5,
                Comentari = "Recomanat.",
                Data = new DateTime(2026, 10, 29, 10, 0, 0, DateTimeKind.Utc)
            },

            new Ressenya
            {
                IdRessenya = 11,
                LlocId = 4,
                UsuariID = 1,
                Neteja = 3,
                Olor = 2,
                Privacitat = 3,
                Comentari = "Es bastant car",
                Data = new DateTime(2026, 10, 30, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 12,
                LlocId = 4,
                UsuariID = 3,
                Neteja = 4,
                Olor = 4,
                Privacitat = 3,
                Comentari = "Correcte i funcional",
                Data = new DateTime(2026, 10, 31, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 13,
                LlocId = 4,
                UsuariID = 5,
                Neteja = 3,
                Olor = 3,
                Privacitat = 4,
                Comentari = "Podria millorar la neteja.",
                Data = new DateTime(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc)
            },

            new Ressenya
            {
                IdRessenya = 14,
                LlocId = 5,
                UsuariID = 2,
                Neteja = 4,
                Olor = 3,
                Privacitat = 4,
                Comentari = "Encara no esta confirmat.",
                Data = new DateTime(2026, 11, 2, 10, 0, 0, DateTimeKind.Utc)
            },
            new Ressenya
            {
                IdRessenya = 15,
                LlocId = 5,
                UsuariID = 4,
                Neteja = 3,
                Olor = 3,
                Privacitat = 3,
                Comentari = "Esperem que es millori.",
                Data = new DateTime(2026, 11, 3, 10, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}