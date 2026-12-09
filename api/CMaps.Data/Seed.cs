using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

public class Seed
{
    public static void Aplicar(ModelBuilder mb)
    {
        mb.Entity<Zona>().HasData(
            new Zona {IdZona = 1, Nom = "Catalunya", Tipus = Enums.TipusZona.PAIS},
            
            new Zona { IdZona = 2, Nom = "Vallès Occidental", Tipus = Enums.TipusZona.COMARCA, IdZonaPare = 1 },
            
            new Zona { IdZona = 3, Nom = "Sabadell", Tipus = Enums.TipusZona.MUNICIPI, IdZonaPare = 2 },
            new Zona { IdZona = 4, Nom = "Terrassa", Tipus = Enums.TipusZona.MUNICIPI, IdZonaPare = 2 },
            
            new Zona { IdZona = 5, Nom = "Centre", Tipus = Enums.TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 6, Nom = "Can Rull", Tipus = Enums.TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 7, Nom = "La Creu Alta", Tipus = Enums.TipusZona.BARRI, IdZonaPare = 3 },
            
            new Zona { IdZona = 8, Nom = "Centre", Tipus = Enums.TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 9, Nom = "Ca n'Aurell", Tipus = Enums.TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 10, Nom = "Sant Pere", Tipus = Enums.TipusZona.BARRI, IdZonaPare = 4 }
            );
        mb.Entity<Usuari>().HasData(
            new Usuari { UsuariID = 1, NomUsuari = "pixelpanda", Email = "pixelpanda@example.com",
                DataRegistre = new DateTime(2026, 9, 1, 10, 0, 0, DateTimeKind.Utc), Karma = 8 },
            new Usuari { UsuariID = 2, NomUsuari = "rodamon_vallès", Email = "rodamon@example.com",
                DataRegistre = new DateTime(2026, 9, 3, 18, 30, 0, DateTimeKind.Utc), Karma = 6 },
            new Usuari { UsuariID = 3, NomUsuari = "lacorredora", Email = "corredora@example.com",
                DataRegistre = new DateTime(2026, 9, 5, 8, 15, 0, DateTimeKind.Utc), Karma = 6 },
            new Usuari { UsuariID = 4, NomUsuari = "bicitronic", Email = "bicitronic@example.com",
                DataRegistre = new DateTime(2026, 9, 10, 12, 0, 0, DateTimeKind.Utc), Karma = 6 },
            new Usuari { UsuariID = 5, NomUsuari = "nit_de_tren", Email = "nitdetren@example.com",
                DataRegistre = new DateTime(2026, 9, 12, 21, 45, 0, DateTimeKind.Utc), Karma = 4 }
            );
        mb.Entity<LlocPublic>().HasData(
            // --- Sabadell ---
            new LlocPublic { LlocID = 1, Nom = "Lavabo Parc de Catalunya", Ubicacio = Geo.Punt(41.5583, 2.0956),
                Adreca = "Parc de Catalunya, Sabadell", Tipus = Enums.TipusLloc.LAVABO,
                EsGratuit = true, Accessible = true, TeCanviador = true, Unisex = true,
                Horari = "08:00-21:00", Estat = Enums.Estat.ACTIU,
                DataAlta = new DateTime(2026, 9, 15, 9, 0, 0, DateTimeKind.Utc), ZonaId = 6, IdCreador = 1 },

            new LlocPublic { LlocID = 2, Nom = "Estació Sabadell Centre", Ubicacio = Geo.Punt(41.5468, 2.1074),
                Adreca = "Plaça d'Espanya, Sabadell", Tipus = Enums.TipusLloc.ESTACIO,
                EsGratuit = true, Accessible = true, TeCanviador = false, Unisex = false,
                Horari = "05:00-00:00", Estat = Enums.Estat.ACTIU,
                DataAlta = new DateTime(2026, 9, 16, 11, 0, 0, DateTimeKind.Utc), ZonaId = 5, IdCreador = 2 },

            new LlocPublic { LlocID = 3, Nom = "Lavabo Plaça Sant Roc", Ubicacio = Geo.Punt(41.5427, 2.1092),
                Adreca = "Plaça de Sant Roc, Sabadell", Tipus = Enums.TipusLloc.LAVABO,
                EsGratuit = false, Preu = 0.50m, Accessible = true, TeCanviador = true, Unisex = true,
                Horari = "09:00-20:00", Estat = Enums.Estat.ACTIU,
                DataAlta = new DateTime(2026, 9, 18, 10, 30, 0, DateTimeKind.Utc), ZonaId = 5, IdCreador = 3 },

            new LlocPublic { LlocID = 4, Nom = "Bosc de Can Deu", Ubicacio = Geo.Punt(41.5650, 2.0800),
                Adreca = "Camí de Can Deu, Sabadell", Tipus = Enums.TipusLloc.BOSC,
                EsGratuit = true, Accessible = true, TeCanviador = false, Unisex = true,
                Horari = null, Estat = Enums.Estat.ACTIU,
                DataAlta = new DateTime(2026, 9, 20, 16, 0, 0, DateTimeKind.Utc), ZonaId = 6, IdCreador = 4 },

            new LlocPublic { LlocID = 5, Nom = "Gasolinera Creu Alta", Ubicacio = Geo.Punt(41.5560, 2.1130),
                Adreca = "Carretera de Terrassa, Sabadell", Tipus = Enums.TipusLloc.GASOLINERA,
                EsGratuit = false, Preu = 1.00m, Accessible = false, TeCanviador = false, Unisex = true,
                Horari = "06:00-22:00", Estat = Enums.Estat.ACTIU,
                DataAlta = new DateTime(2026, 9, 22, 8, 0, 0, DateTimeKind.Utc), ZonaId = 7, IdCreador = 5 },

            // --- Terrassa ---
            new LlocPublic { LlocID = 6, Nom = "Estació Terrassa Rambla", Ubicacio = Geo.Punt(41.5630, 2.0110),
                Adreca = "Rambla d'Egara, Terrassa", Tipus = Enums.TipusLloc.ESTACIO,
                EsGratuit = true, Accessible = true, TeCanviador = true, Unisex = false,
                Horari = "05:00-00:00", Estat = Enums.Estat.ACTIU,
                DataAlta = new DateTime(2026, 9, 24, 12, 0, 0, DateTimeKind.Utc), ZonaId = 8, IdCreador = 1 },

            new LlocPublic { LlocID = 7, Nom = "Prat del Parc de Vallparadís", Ubicacio = Geo.Punt(41.5660, 2.0195),
                Adreca = "Parc de Vallparadís, Terrassa", Tipus = Enums.TipusLloc.PRAT,
                EsGratuit = true, Accessible = true, TeCanviador = false, Unisex = true,
                Horari = null, Estat = Enums.Estat.ACTIU,
                DataAlta = new DateTime(2026, 9, 26, 17, 0, 0, DateTimeKind.Utc), ZonaId = 10, IdCreador = 2 },

            new LlocPublic { LlocID = 8, Nom = "Lavabo Plaça Vella", Ubicacio = Geo.Punt(41.5636, 2.0094),
                Adreca = "Plaça Vella, Terrassa", Tipus = Enums.TipusLloc.LAVABO,
                EsGratuit = true, Accessible = true, TeCanviador = false, Unisex = true,
                Horari = "10:00-20:00", Estat = Enums.Estat.PENDENT_REVISIO,
                DataAlta = new DateTime(2026, 9, 28, 10, 0, 0, DateTimeKind.Utc), ZonaId = 8, IdCreador = 3 },

            new LlocPublic { LlocID = 9, Nom = "Vestidor Camp de Ca n'Aurell", Ubicacio = Geo.Punt(41.5580, 2.0050),
                Adreca = "Carrer de Ca n'Aurell, Terrassa", Tipus = Enums.TipusLloc.VESTIDOR,
                EsGratuit = true, Accessible = false, TeCanviador = false, Unisex = false,
                Horari = "17:00-22:00", Estat = Enums.Estat.TANCAT,
                DataAlta = new DateTime(2026, 9, 30, 19, 0, 0, DateTimeKind.Utc), ZonaId = 9, IdCreador = 4 },

            new LlocPublic { LlocID = 10, Nom = "Lavabo Mercat de la Independència", Ubicacio = Geo.Punt(41.5605, 2.0137),
                Adreca = "Plaça de la Independència, Terrassa", Tipus = Enums.TipusLloc.LAVABO,
                EsGratuit = true, Accessible = true, TeCanviador = true, Unisex = true,
                Horari = "08:00-14:00", Estat = Enums.Estat.ACTIU,
                DataAlta = new DateTime(2026, 10, 2, 9, 12, 0, DateTimeKind.Utc), ZonaId = 8, IdCreador = 5 }
        );
        mb.Entity<Ressenya>().HasData(
            // Lloc 1 (creador 1): 4 ressenyes
            new Ressenya { IdRessenya = 1, LlocId = 1, UsuariID = 2, Neteja = 5, Olor = 4, Privacitat = 4,
                Comentari = "Molt net i amb canviador.", Data = new DateTime(2026, 10, 3, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 2, LlocId = 1, UsuariID = 3, Neteja = 4, Olor = 4, Privacitat = 3,
                Comentari = "Bé, però hi ha cua els caps de setmana.", Data = new DateTime(2026, 10, 4, 12, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 3, LlocId = 1, UsuariID = 4, Neteja = 3, Olor = 3, Privacitat = 4,
                Comentari = null, Data = new DateTime(2026, 10, 5, 17, 30, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 4, LlocId = 1, UsuariID = 5, Neteja = 5, Olor = 5, Privacitat = 5,
                Comentari = "El millor del parc.", Data = new DateTime(2026, 10, 6, 9, 0, 0, DateTimeKind.Utc) },

            // Lloc 2 (creador 2)
            new Ressenya { IdRessenya = 5, LlocId = 2, UsuariID = 1, Neteja = 2, Olor = 2, Privacitat = 3,
                Comentari = "Típic lavabo d'estació.", Data = new DateTime(2026, 10, 7, 8, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 6, LlocId = 2, UsuariID = 3, Neteja = 3, Olor = 2, Privacitat = 3,
                Comentari = null, Data = new DateTime(2026, 10, 8, 19, 0, 0, DateTimeKind.Utc) },

            // Lloc 3 (creador 3)
            new Ressenya { IdRessenya = 7, LlocId = 3, UsuariID = 1, Neteja = 4, Olor = 4, Privacitat = 5,
                Comentari = "Val la pena pagar.", Data = new DateTime(2026, 10, 9, 11, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 8, LlocId = 3, UsuariID = 2, Neteja = 5, Olor = 4, Privacitat = 4,
                Comentari = null, Data = new DateTime(2026, 10, 10, 13, 0, 0, DateTimeKind.Utc) },

            // Lloc 4 (creador 4)
            new Ressenya { IdRessenya = 9, LlocId = 4, UsuariID = 5, Neteja = 3, Olor = 5, Privacitat = 2,
                Comentari = "Natura pura, privacitat zero.", Data = new DateTime(2026, 10, 11, 16, 0, 0, DateTimeKind.Utc) },

            // Lloc 5 (creador 5)
            new Ressenya { IdRessenya = 10, LlocId = 5, UsuariID = 1, Neteja = 2, Olor = 1, Privacitat = 3,
                Comentari = "Car i brut.", Data = new DateTime(2026, 10, 12, 7, 30, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 11, LlocId = 5, UsuariID = 4, Neteja = 3, Olor = 2, Privacitat = 3,
                Comentari = null, Data = new DateTime(2026, 10, 13, 20, 0, 0, DateTimeKind.Utc) },

            // Lloc 6 (creador 1)
            new Ressenya { IdRessenya = 12, LlocId = 6, UsuariID = 2, Neteja = 4, Olor = 3, Privacitat = 4,
                Comentari = "Correcte.", Data = new DateTime(2026, 10, 14, 9, 0, 0, DateTimeKind.Utc) },

            // Lloc 7 (creador 2)
            new Ressenya { IdRessenya = 13, LlocId = 7, UsuariID = 4, Neteja = 4, Olor = 5, Privacitat = 2,
                Comentari = null, Data = new DateTime(2026, 10, 15, 18, 0, 0, DateTimeKind.Utc) },

            // Lloc 10 (creador 5)
            new Ressenya { IdRessenya = 14, LlocId = 10, UsuariID = 3, Neteja = 4, Olor = 4, Privacitat = 4,
                Comentari = "Net i ben cuidat.", Data = new DateTime(2026, 10, 16, 10, 0, 0, DateTimeKind.Utc) },
            new Ressenya { IdRessenya = 15, LlocId = 10, UsuariID = 1, Neteja = 5, Olor = 4, Privacitat = 4,
                Comentari = null, Data = new DateTime(2026, 10, 17, 12, 0, 0, DateTimeKind.Utc) }
            // Llocs 8 i 9: sense ressenyes
        );
    }
}