using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NonoRivals.PL.Entities;


namespace NonoRivals.PL.Data
{
    public class NonoRivalsEntities : DbContext
    {

        Guid[] ageBracketId = new Guid[100];
        Guid[] ageZipBracketId = new Guid[100];
        Guid[] cellId = new Guid[100];
        Guid[] clueId = new Guid[100];
        Guid[] difficultyId = new Guid[100];
        Guid[] gridId = new Guid[100];
        Guid[] leaderboardId = new Guid[100];
        Guid[] playerId = new Guid[100];
        Guid[] prizeSplitId = new Guid[100];
        Guid[] puzzleId = new Guid[100];
        Guid[] puzzleStorageId = new Guid[100];
        Guid[] subscriptionId = new Guid[100];
        Guid[] subscriptionStatusId = new Guid[100];
        Guid[] tournamentId = new Guid[100];
        Guid[] tournamentStatusId = new Guid[100];
        Guid[] telemeteryEventId = new Guid[100];
        Guid[] walletId = new Guid[100];
        Guid[] zipBracketId = new Guid[100];

        public virtual DbSet<tblAgeBracket> tblAgeBrackets { get; set; }
        public virtual DbSet<tblAgeZipBracket> tblAgeZipBrackets { get; set; }
        public virtual DbSet<tblCell> tblCells { get; set; }
        public virtual DbSet<tblClue> tblClues { get; set; }
        public virtual DbSet<tblDifficulty> tblDifficulties { get; set; }
        public virtual DbSet<tblGrid> tblGrids { get; set; }
        public virtual DbSet<tblLeaderboard> tblLeaderboards { get; set; }
        public virtual DbSet<tblPlayer> tblPlayers { get; set; }
        public virtual DbSet<tblPrizeSplit> tblPrizeSplits { get; set; }
        public virtual DbSet<tblPuzzle> tblPuzzles { get; set; }
        public virtual DbSet<tblPuzzleStorage> tblPuzzleStorages { get; set; }
        public virtual DbSet<tblSubscription> tblSubscriptions { get; set; }
        public virtual DbSet<tblSubscriptionStatus> tblSubscriptionStatuses { get; set; }
        public virtual DbSet<tblTelemeteryEvent> tblTelemeteryEvents { get; set; }
        public virtual DbSet<tblTournament> tblTournaments { get; set; }
        public virtual DbSet<tblTournamentStatus> tblTournamentStatuses { get; set; }
        public virtual DbSet<tblWallet> tblWallets { get; set; }
        public virtual DbSet<tblZipBracket> tblZipBrackets { get; set; }


        public NonoRivalsEntities(DbContextOptions<NonoRivalsEntities> options) : base(options)
        {
        }
        public NonoRivalsEntities()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            CreateDifficulty(modelBuilder);
            CreateAgeBracket(modelBuilder);
            CreateZipBracket(modelBuilder);
            CreateAgeZipBracket(modelBuilder);
            CreateTournamentStatus(modelBuilder);
            CreateTournament(modelBuilder);
            CreatePrizeSplit(modelBuilder);
            CreateSubscriptionStatus(modelBuilder);
            CreateLeaderboard(modelBuilder);
            CreatePlayer(modelBuilder);
            CreateGrid(modelBuilder);
            CreateWallet(modelBuilder);
            CreateSubscription(modelBuilder);
            CreatePuzzleStorage(modelBuilder);
            CreatePuzzle(modelBuilder);
            CreateCell(modelBuilder);
            CreateClue(modelBuilder);
            CreateTelemeteryEvent(modelBuilder);
        }
        private void CreateAgeBracket(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < ageBracketId.Length; i++)
            {
                ageBracketId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblAgeBracket>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.MinAge).IsRequired();
                entity.Property(e => e.MaxAge).IsRequired();
                entity.HasMany(e => e.PlayerIds)
                .WithOne(ab => ab.AgeBracket)
                .HasForeignKey(e => e.AgeBracketId).OnDelete(DeleteBehavior.Restrict);
            });
            List<tblAgeBracket> ageBracket = new List<tblAgeBracket>
            {
                new tblAgeBracket { Id = ageBracketId[0], Name = "0-4", MinAge = 0, MaxAge = 4},
                new tblAgeBracket { Id = ageBracketId[1], Name = "5-8", MinAge = 5, MaxAge = 8},
                new tblAgeBracket { Id = ageBracketId[2], Name = "9-12", MinAge = 9, MaxAge = 12},
                new tblAgeBracket { Id = ageBracketId[3], Name = "13-16", MinAge = 13, MaxAge = 16},
                new tblAgeBracket { Id = ageBracketId[4], Name = "17-20", MinAge = 17, MaxAge = 20},
                new tblAgeBracket { Id = ageBracketId[5], Name = "21-24", MinAge = 21, MaxAge = 24},
                new tblAgeBracket { Id = ageBracketId[6], Name = "25-28", MinAge = 25, MaxAge = 28},
                new tblAgeBracket { Id = ageBracketId[7], Name = "29-32", MinAge = 29, MaxAge = 32},
                new tblAgeBracket { Id = ageBracketId[8], Name = "33-36", MinAge = 33, MaxAge = 36},
                new tblAgeBracket { Id = ageBracketId[9], Name = "37-40", MinAge = 37, MaxAge = 40},
                new tblAgeBracket { Id = ageBracketId[10], Name = "41-44", MinAge = 41, MaxAge = 44},
                new tblAgeBracket { Id = ageBracketId[11], Name = "45-48", MinAge = 45, MaxAge = 48},
                new tblAgeBracket { Id = ageBracketId[12], Name = "49-52", MinAge = 49, MaxAge = 52},
                new tblAgeBracket { Id = ageBracketId[13], Name = "53-56", MinAge = 53, MaxAge = 56},
                new tblAgeBracket { Id = ageBracketId[14], Name = "57-60", MinAge = 57, MaxAge = 60},
                new tblAgeBracket { Id = ageBracketId[15], Name = "61-64", MinAge = 61, MaxAge = 64},
                new tblAgeBracket { Id = ageBracketId[16], Name = "65-68", MinAge = 65, MaxAge = 68},
                new tblAgeBracket { Id = ageBracketId[17], Name = "69-72", MinAge = 69, MaxAge = 72},
                new tblAgeBracket { Id = ageBracketId[18], Name = "73-76", MinAge = 73, MaxAge = 76},
                new tblAgeBracket { Id = ageBracketId[19], Name = "77-80", MinAge = 77, MaxAge = 80},
                new tblAgeBracket { Id = ageBracketId[20], Name = "81-84", MinAge = 81, MaxAge = 84},
                new tblAgeBracket { Id = ageBracketId[21], Name = "85-88", MinAge = 85, MaxAge = 88},
                new tblAgeBracket { Id = ageBracketId[22], Name = "89-92", MinAge = 89, MaxAge = 92},
                new tblAgeBracket { Id = ageBracketId[23], Name = "93-96", MinAge = 93, MaxAge = 96},
                new tblAgeBracket { Id = ageBracketId[24], Name = "97-100", MinAge = 97, MaxAge = 100}
            };
            modelBuilder.Entity<tblAgeBracket>().HasData(ageBracket);
        }
        private void CreateAgeZipBracket(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < ageZipBracketId.Length; i++)
            {
                ageZipBracketId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblAgeZipBracket>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.AgeBracket)
                .WithMany(ab => ab.AgeZipBrackets)
                .HasForeignKey(e => e.AgeBracketId).OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.HasOne(e => e.ZipBracket)
                .WithMany(zb => zb.AgeZipBrackets)
                .HasForeignKey(e => e.ZipBracketId).OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.HasMany(e => e.PlayerIds)
                .WithOne(p => p.AgeZipBracket)
                .HasForeignKey(p => p.AgeZipBracketId).OnDelete(DeleteBehavior.SetNull);
            });
            List<tblAgeZipBracket> ageZipBrackets = new()
            {
                new tblAgeZipBracket { Id = ageZipBracketId[0], AgeBracketId = ageBracketId[2], ZipBracketId = zipBracketId[2] },
                new tblAgeZipBracket { Id = ageZipBracketId[1], AgeBracketId = ageBracketId[1], ZipBracketId = zipBracketId[0] },
                new tblAgeZipBracket { Id = ageZipBracketId[2], AgeBracketId = ageBracketId[3], ZipBracketId = zipBracketId[1] }
            };
            modelBuilder.Entity<tblAgeZipBracket>().HasData(ageZipBrackets);
        }
        private void CreateCell(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < cellId.Length; i++)
            {
                cellId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblCell>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Grid)
                    .WithMany(g => g.Cells)
                    .HasForeignKey(e => e.GridId)
                    .OnDelete(DeleteBehavior.Cascade).IsRequired();
                // Composite index for efficient lookups
                entity.HasIndex(e => new { e.GridId, e.Row, e.Column }).IsUnique();
            });
            List<tblCell> cells = new List<tblCell>
{
    new tblCell { Id = cellId[0], GridId = gridId[0], Row = 0, Column = 0, value = tblCell.Value.filled},
    new tblCell { Id = cellId[1], GridId = gridId[0], Row = 0, Column = 1, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[2], GridId = gridId[0], Row = 0, Column = 2, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[3], GridId = gridId[0], Row = 0, Column = 3, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[4], GridId = gridId[0], Row = 0, Column = 4, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[5], GridId = gridId[0], Row = 0, Column = 5, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[6], GridId = gridId[0], Row = 0, Column = 6, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[7], GridId = gridId[0], Row = 0, Column = 7, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[8], GridId = gridId[0], Row = 0, Column = 8, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[9], GridId = gridId[0], Row = 0, Column = 9, value = tblCell.Value.unfilled },

    new tblCell { Id = cellId[10], GridId = gridId[0], Row = 1, Column = 0, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[11], GridId = gridId[0], Row = 1, Column = 1, value = tblCell.Value.filled},
    new tblCell { Id = cellId[12], GridId = gridId[0], Row = 1, Column = 2, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[13], GridId = gridId[0], Row = 1, Column = 3, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[14], GridId = gridId[0], Row = 1, Column = 4, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[15], GridId = gridId[0], Row = 1, Column = 5, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[16], GridId = gridId[0], Row = 1, Column = 6, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[17], GridId = gridId[0], Row = 1, Column = 7, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[18], GridId = gridId[0], Row = 1, Column = 8, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[19], GridId = gridId[0], Row = 1, Column = 9, value = tblCell.Value.unfilled },

    new tblCell { Id = cellId[20], GridId = gridId[0], Row = 2, Column = 0, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[21], GridId = gridId[0], Row = 2, Column = 1, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[22], GridId = gridId[0], Row = 2, Column = 2, value = tblCell.Value.filled },
    new tblCell { Id = cellId[23], GridId = gridId[0], Row = 2, Column = 3, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[24], GridId = gridId[0], Row = 2, Column = 4, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[25], GridId = gridId[0], Row = 2, Column = 5, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[26], GridId = gridId[0], Row = 2, Column = 6, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[27], GridId = gridId[0], Row = 2, Column = 7, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[28], GridId = gridId[0], Row = 2, Column = 8, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[29], GridId = gridId[0], Row = 2, Column = 9, value = tblCell.Value.unfilled },

    new tblCell { Id = cellId[30], GridId = gridId[0], Row = 3, Column = 0, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[31], GridId = gridId[0], Row = 3, Column = 1, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[32], GridId = gridId[0], Row = 3, Column = 2, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[33], GridId = gridId[0], Row = 3, Column = 3, value = tblCell.Value.filled},
    new tblCell { Id = cellId[34], GridId = gridId[0], Row = 3, Column = 4, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[35], GridId = gridId[0], Row = 3, Column = 5, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[36], GridId = gridId[0], Row = 3, Column = 6, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[37], GridId = gridId[0], Row = 3, Column = 7, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[38], GridId = gridId[0], Row = 3, Column = 8, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[39], GridId = gridId[0], Row = 3, Column = 9, value = tblCell.Value.unfilled },

    new tblCell { Id = cellId[40], GridId = gridId[0], Row = 4, Column = 0, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[41], GridId = gridId[0], Row = 4, Column = 1, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[42], GridId = gridId[0], Row = 4, Column = 2, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[43], GridId = gridId[0], Row = 4, Column = 3, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[44], GridId = gridId[0], Row = 4, Column = 4, value = tblCell.Value.filled},
    new tblCell { Id = cellId[45], GridId = gridId[0], Row = 4, Column = 5, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[46], GridId = gridId[0], Row = 4, Column = 6, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[47], GridId = gridId[0], Row = 4, Column = 7, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[48], GridId = gridId[0], Row = 4, Column = 8, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[49], GridId = gridId[0], Row = 4, Column = 9, value = tblCell.Value.unfilled },

    new tblCell { Id = cellId[50], GridId = gridId[0], Row = 5, Column = 0, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[51], GridId = gridId[0], Row = 5, Column = 1, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[52], GridId = gridId[0], Row = 5, Column = 2, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[53], GridId = gridId[0], Row = 5, Column = 3, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[54], GridId = gridId[0], Row = 5, Column = 4, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[55], GridId = gridId[0], Row = 5, Column = 5, value = tblCell.Value.filled },
    new tblCell { Id = cellId[56], GridId = gridId[0], Row = 5, Column = 6, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[57], GridId = gridId[0], Row = 5, Column = 7, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[58], GridId = gridId[0], Row = 5, Column = 8, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[59], GridId = gridId[0], Row = 5, Column = 9, value = tblCell.Value.unfilled },

    new tblCell { Id = cellId[60], GridId = gridId[0], Row = 6, Column = 0, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[61], GridId = gridId[0], Row = 6, Column = 1, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[62], GridId = gridId[0], Row = 6, Column = 2, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[63], GridId = gridId[0], Row = 6, Column = 3, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[64], GridId = gridId[0], Row = 6, Column = 4, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[65], GridId = gridId[0], Row = 6, Column = 5, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[66], GridId = gridId[0], Row = 6, Column = 6, value = tblCell.Value.filled },
    new tblCell { Id = cellId[67], GridId = gridId[0], Row = 6, Column = 7, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[68], GridId = gridId[0], Row = 6, Column = 8, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[69], GridId = gridId[0], Row = 6, Column = 9, value = tblCell.Value.unfilled },

    new tblCell { Id = cellId[70], GridId = gridId[0], Row = 7, Column = 0, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[71], GridId = gridId[0], Row = 7, Column = 1, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[72], GridId = gridId[0], Row = 7, Column = 2, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[73], GridId = gridId[0], Row = 7, Column = 3, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[74], GridId = gridId[0], Row = 7, Column = 4, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[75], GridId = gridId[0], Row = 7, Column = 5, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[76], GridId = gridId[0], Row = 7, Column = 6, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[77], GridId = gridId[0], Row = 7, Column = 7, value = tblCell.Value.filled },
    new tblCell { Id = cellId[78], GridId = gridId[0], Row = 7, Column = 8, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[79], GridId = gridId[0], Row = 7, Column = 9, value = tblCell.Value.unfilled },

    new tblCell { Id = cellId[80], GridId = gridId[0], Row = 8, Column = 0, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[81], GridId = gridId[0], Row = 8, Column = 1, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[82], GridId = gridId[0], Row = 8, Column = 2, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[83], GridId = gridId[0], Row = 8, Column = 3, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[84], GridId = gridId[0], Row = 8, Column = 4, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[85], GridId = gridId[0], Row = 8, Column = 5, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[86], GridId = gridId[0], Row = 8, Column = 6, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[87], GridId = gridId[0], Row = 8, Column = 7, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[88], GridId = gridId[0], Row = 8, Column = 8, value = tblCell.Value.filled },
    new tblCell { Id = cellId[89], GridId = gridId[0], Row = 8, Column = 9, value = tblCell.Value.unfilled },

    new tblCell { Id = cellId[90], GridId = gridId[0], Row = 9, Column = 0, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[91], GridId = gridId[0], Row = 9, Column = 1, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[92], GridId = gridId[0], Row = 9, Column = 2, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[93], GridId = gridId[0], Row = 9, Column = 3, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[94], GridId = gridId[0], Row = 9, Column = 4, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[95], GridId = gridId[0], Row = 9, Column = 5, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[96], GridId = gridId[0], Row = 9, Column = 6, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[97], GridId = gridId[0], Row = 9, Column = 7, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[98], GridId = gridId[0], Row = 9, Column = 8, value = tblCell.Value.unfilled },
    new tblCell { Id = cellId[99], GridId = gridId[0], Row = 9, Column = 9, value = tblCell.Value.filled }
};
            modelBuilder.Entity<tblCell>().HasData(cells);
        }
        private void CreateClue(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < clueId.Length; i++)
            {
                clueId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblClue>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Grid)
                    .WithMany()
                    .HasForeignKey(e => e.GridId)
                    .OnDelete(DeleteBehavior.Cascade).IsRequired();
                // Composite index for efficient lookups
                entity.HasIndex(e => new { e.GridId, e.ClueType, e.Index }).IsUnique();
            });
            List<tblClue> clues = new List<tblClue>
            {
                new tblClue { Id = clueId[0], GridId = gridId[0], ClueType = "Row", Index = 0, Values = "1" },
                new tblClue { Id = clueId[1], GridId = gridId[0], ClueType = "Row", Index = 1, Values = "1" },
                new tblClue { Id = clueId[2], GridId = gridId[0], ClueType = "Row", Index = 2, Values = "1" },
                new tblClue { Id = clueId[3], GridId = gridId[0], ClueType = "Row", Index = 3, Values = "1" },
                new tblClue { Id = clueId[4], GridId = gridId[0], ClueType = "Row", Index = 4, Values = "1" },
                new tblClue { Id = clueId[5], GridId = gridId[0], ClueType = "Row", Index = 5, Values = "1" },
                new tblClue { Id = clueId[6], GridId = gridId[0], ClueType = "Row", Index = 6, Values = "1" },
                new tblClue { Id = clueId[7], GridId = gridId[0], ClueType = "Row", Index = 7, Values = "1" },
                new tblClue { Id = clueId[8], GridId = gridId[0], ClueType = "Row", Index = 8, Values = "1" },
                new tblClue { Id = clueId[9], GridId = gridId[0], ClueType = "Row", Index = 9, Values = "1" },

                new tblClue { Id = clueId[10], GridId = gridId[0], ClueType = "Column", Index = 0, Values = "1" },
                new tblClue { Id = clueId[11], GridId = gridId[0], ClueType = "Column", Index = 1, Values = "1" },
                new tblClue { Id = clueId[12], GridId = gridId[0], ClueType = "Column", Index = 2, Values = "1" },
                new tblClue { Id = clueId[13], GridId = gridId[0], ClueType = "Column", Index = 3, Values = "1" },
                new tblClue { Id = clueId[14], GridId = gridId[0], ClueType = "Column", Index = 4, Values = "1" },
                new tblClue { Id = clueId[15], GridId = gridId[0], ClueType = "Column", Index = 5, Values = "1" },
                new tblClue { Id = clueId[16], GridId = gridId[0], ClueType = "Column", Index = 6, Values = "1" },
                new tblClue { Id = clueId[17], GridId = gridId[0], ClueType = "Column", Index = 7, Values = "1" },
                new tblClue { Id = clueId[18], GridId = gridId[0], ClueType = "Column", Index = 8, Values = "1" },
                new tblClue { Id = clueId[19], GridId = gridId[0], ClueType = "Column", Index = 9, Values = "1" }
            };
            modelBuilder.Entity<tblClue>().HasData(clues);
        }
        private void CreateDifficulty(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < difficultyId.Length; i++)
            {
                difficultyId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblDifficulty>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
            });
            List<tblDifficulty> difficulties = new List<tblDifficulty>
            {
                new tblDifficulty { Id = difficultyId[0], Name = "Practice" },
                new tblDifficulty { Id = difficultyId[1], Name = "Easy" },
                new tblDifficulty { Id = difficultyId[2], Name = "Medium" },
                new tblDifficulty { Id = difficultyId[3], Name = "Hard" }
            };
            modelBuilder.Entity<tblDifficulty>().HasData(difficulties);
        }
        private void CreateGrid(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < gridId.Length; i++)
            {
                gridId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblGrid>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasMany(e => e.Cells)
                .WithOne(c => c.Grid)
                .HasForeignKey(c => c.GridId).OnDelete(DeleteBehavior.Cascade).IsRequired();
                entity.HasMany(e => e.Clues)
                .WithOne(c => c.Grid)
                .HasForeignKey(c => c.GridId).OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
                entity.HasOne(e => e.Difficulty)
                .WithMany(d => d.Grids)
                .HasForeignKey(e => e.DifficultyId).OnDelete(DeleteBehavior.Restrict).IsRequired();
            });
            List<tblGrid> grids = new()
            {
                new tblGrid
                {
                    Id = gridId[0],
                    DifficultyId = difficultyId[0] // Practice

                },
                new tblGrid
                    {
                        Id = gridId[1],
                        DifficultyId = difficultyId[1] // Easy
    
                    },
                    new tblGrid
                    {
                        Id = gridId[2],
                        DifficultyId = difficultyId[2] // Medium
    
                    }
            };
            modelBuilder.Entity<tblGrid>().HasData(grids);
        }
        private void CreateLeaderboard(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < leaderboardId.Length; i++)
            {
                leaderboardId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblLeaderboard>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Score).IsRequired();
                entity.HasMany(e => e.Players)
                .WithOne(p => p.Leaderboard)
                .HasForeignKey(p => p.LeaderboardId);
            });
        }
        private void CreatePlayer(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < playerId.Length; i++)
            {
                playerId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblPlayer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired();
                entity.Property(e => e.Email).IsRequired();
                entity.Property(e => e.password).IsRequired();
                entity.Property(e => e.BirthDate).IsRequired();
                entity.Property(e => e.Age).IsRequired();
                entity.Property(e => e.Zip).IsRequired();
                entity.Property(e => e.CurrentTournamentScore).IsRequired();
                entity.Property(e => e.ThemeId).IsRequired();
            });
            List<tblPlayer> players = new()
            {
                new tblPlayer
                {
                    Id = playerId[0],
                    Username = "Alpha",
                    Email = "alpha@test.com",
                    password = "hashed",
                    BirthDate = new DateOnly(2000,1,1),
                    Age = 25,
                    Zip = 90210,
                    CurrentTournamentScore = 150,
                    ThemeId = 4,
                    AgeBracketId = ageBracketId[6],
                    ZipBracketId = zipBracketId[2],
                    AgeZipBracketId = ageZipBracketId[0]
                },
                new tblPlayer
                {
                    Id = playerId[1],
                    Username = "Bravo",
                    Email = "bravo@test.com",
                    password = "hashed",
                    BirthDate = new DateOnly(2010,5,1),
                    Age = 15,
                    Zip = 15000,
                    CurrentTournamentScore = 90,
                    ThemeId = 1,
                    AgeBracketId = ageBracketId[3],
                    ZipBracketId = zipBracketId[0],
                    AgeZipBracketId = ageZipBracketId[1]
                },
                new tblPlayer
                {
                    Id = playerId[2],
                    Username = "Charlie",
                    Email = "charlie@test.com",
                    password = "hashed",
                    BirthDate = new DateOnly(1985,10,1),
                    Age = 38,
                    Zip = 10001,
                    CurrentTournamentScore = 120,
                    ThemeId = 2,
                    AgeBracketId = ageBracketId[5],
                    ZipBracketId = zipBracketId[1],
                    AgeZipBracketId = ageZipBracketId[2]

                }
            };
            modelBuilder.Entity<tblPlayer>().HasData(players);
        }
        private void CreatePrizeSplit(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < prizeSplitId.Length; i++)
            {
                prizeSplitId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblPrizeSplit>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Percent).IsRequired();
                entity.Property(e => e.Place).IsRequired();
                entity.HasOne(e => e.Tournament)
                .WithMany(t => t.PrizeSplits)
                .HasForeignKey(e => e.TournamentId);
            });
            List<tblPrizeSplit> prizeSplits = new()
            {
                new tblPrizeSplit { Id = prizeSplitId[0], TournamentId = tournamentId[0], Percent = 45, Place = 1 },
                new tblPrizeSplit { Id = prizeSplitId[1], TournamentId = tournamentId[0], Percent = 10, Place = 2 },
                new tblPrizeSplit { Id = prizeSplitId[2], TournamentId = tournamentId[0], Percent = 5, Place = 3 }
            };
            modelBuilder.Entity<tblPrizeSplit>().HasData(prizeSplits);
        }
        private void CreatePuzzle(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < puzzleId.Length; i++)
            {
                puzzleId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblPuzzle>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PuzzleErrors).IsRequired();
                entity.Property(e => e.PuzzleScore).IsRequired();
                entity.Property(e => e.IsChecked).IsRequired();
                entity.Property(e => e.PuzzleScore).IsRequired();
                entity.HasOne(e => e.Grid)
                .WithOne(g => g.Puzzle)
                .HasForeignKey<tblPuzzle>(p => p.GridId);

            });
            List<tblPuzzle> puzzles = new()
            {
                new tblPuzzle
                {
                    Id = puzzleId[0],
                    GridId = gridId[0],
                    PuzzleErrors = 0,
                    PuzzleScore = 10,
                    IsChecked = false,
                    PuzzleStorageId = puzzleStorageId[0]
                }
            };
            modelBuilder.Entity<tblPuzzle>().HasData(puzzles);
        }
        private void CreatePuzzleStorage(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < puzzleStorageId.Length; i++)
            {
                puzzleStorageId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblPuzzleStorage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Player)
                .WithOne(p => p.PuzzleStorage)
                .HasForeignKey<tblPuzzleStorage>(e => e.PlayerId)
                 .OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.Puzzles)
                .WithOne(p => p.PuzzleStorage)
                .HasForeignKey(p => p.PuzzleStorageId).OnDelete(DeleteBehavior.Cascade);
            });
            List<tblPuzzleStorage> puzzleStorages = new()
            {
                new tblPuzzleStorage
                {
                    Id = puzzleStorageId[0],
                    PlayerId = playerId[0]
                }
            };
            modelBuilder.Entity<tblPuzzleStorage>().HasData(puzzleStorages);
        }
        private void CreateSubscription(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < subscriptionId.Length; i++)
            {
                subscriptionId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblSubscription>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.StartDate).IsRequired();
                entity.Property(e => e.AutoRenew).IsRequired();
                entity.HasOne(e => e.Player)
                .WithOne(p => p.Subscription)
                .HasForeignKey<tblSubscription>(e => e.PlayerId);
                entity.Property(e => e.EndDate);
                entity.Property(e => e.HoldUntil);
                entity.HasOne(e => e.Status)
                .WithMany(s => s.Subscriptions)
                .HasForeignKey(e => e.SubscriptionStatusId);

            });
            List<tblSubscription> subscriptions = new()
            {
                new tblSubscription
                {
                    Id = subscriptionId[0],
                    PlayerId = playerId[0],
                    StartDate = DateTime.Now.AddMonths(-1),
                    AutoRenew = true,
                    SubscriptionStatusId = subscriptionStatusId[1]
                }
            };
            modelBuilder.Entity<tblSubscription>().HasData(subscriptions);
        }
        private void CreateSubscriptionStatus(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < subscriptionStatusId.Length; i++)
            {
                subscriptionStatusId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblSubscriptionStatus>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description).IsRequired();
            });
            List<tblSubscriptionStatus> subscriptionStatuses = new List<tblSubscriptionStatus>
            {
                new tblSubscriptionStatus { Id = subscriptionStatusId[0], Description = "HoldingForTournament" },
                new tblSubscriptionStatus { Id = subscriptionStatusId[1], Description = "Active" },
                new tblSubscriptionStatus { Id = subscriptionStatusId[2], Description = "Suspended" },
                new tblSubscriptionStatus { Id = subscriptionStatusId[3], Description = "Cancelled" },
                new tblSubscriptionStatus { Id = subscriptionStatusId[4], Description = "Inactive" }
            };
            modelBuilder.Entity<tblSubscriptionStatus>().HasData(subscriptionStatuses);
        }
        private void CreateTelemeteryEvent(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < telemeteryEventId.Length; i++)
            {
                telemeteryEventId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblTelemeteryEvent>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.StartTime).IsRequired();
                entity.Property(e => e.EndTime).IsRequired();
                entity.Property(e => e.DidCheat).IsRequired();
                entity.HasOne(e => e.Player)
                .WithMany(p => p.TelemetryEvents)
                .HasForeignKey(e => e.PlayerId);
                entity.HasOne(e => e.Puzzle)
                .WithOne(p => p.TelemetryEvent)
                .HasForeignKey<tblTelemeteryEvent>(e => e.PuzzleId);
            });
            List<tblTelemeteryEvent> telemetryEvents = new()
            {
                new tblTelemeteryEvent
                {
                    Id = telemeteryEventId[0],
                    PlayerId = playerId[0],
                    PuzzleId = puzzleId[0],
                    StartTime = DateTime.Now.AddMinutes(-5),
                    EndTime = DateTime.Now,
                    DidCheat = false
                }
            };
            modelBuilder.Entity<tblTelemeteryEvent>().HasData(telemetryEvents);
        }
        private void CreateTournament(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < tournamentId.Length; i++)
            {
                tournamentId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblTournament>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MaxPlayers).IsRequired();
                entity.Property(e => e.PoolValue).IsRequired();
                entity.HasOne(e => e.AgeZipBracket)
                .WithMany(ab => ab.Tournaments)
                .HasForeignKey(e => e.AgeZipBracketId);
                entity.Property(e => e.CreatedOn).IsRequired();
                entity.HasMany(e => e.Players)
                .WithOne(e => e.Tournament)
                .HasForeignKey(e => e.TournamentId).OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.StartDate).IsRequired();
                entity.Property(e => e.EndDate).IsRequired();
                entity.HasMany(e => e.PrizeSplits)
                .WithOne(ps => ps.Tournament)
                .HasForeignKey(ps => ps.TournamentId);
                entity.HasOne(e => e.Status)
                .WithMany(ts => ts.Tournaments)
                .HasForeignKey(e => e.TournamentStatusId);
            });
            List<tblTournament> tournaments = new()
            {
                new tblTournament
                {
                    Id = tournamentId[0],
                    MaxPlayers = 10000000,
                    PoolValue = 0,
                    AgeZipBracketId = ageZipBracketId[0],
                    CreatedOn = DateTime.Now,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(14),
                    TournamentStatusId = tournamentStatusId[1]
                },
                new tblTournament
                {
                    Id = tournamentId[1],
                    MaxPlayers = 10,
                    PoolValue = 70,
                    AgeZipBracketId = ageZipBracketId[1],
                    CreatedOn = DateTime.Now,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(14),
                    TournamentStatusId = tournamentStatusId[1]
                },
                new tblTournament
                {
                    Id = tournamentId[2],
                    MaxPlayers = 10,
                    PoolValue = 70,
                    AgeZipBracketId = ageZipBracketId[1],
                    CreatedOn = DateTime.Now,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(14),
                    TournamentStatusId = tournamentStatusId[1]
                }
            };
            modelBuilder.Entity<tblTournament>().HasData(tournaments);
        }
        private void CreateTournamentStatus(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < tournamentStatusId.Length; i++)
            {
                tournamentStatusId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblTournamentStatus>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description).IsRequired();
            });
            List<tblTournamentStatus> tournamentStatuses = new List<tblTournamentStatus>
            {
                new tblTournamentStatus { Id = tournamentStatusId[0], Description = "Open" },
                new tblTournamentStatus { Id = tournamentStatusId[1], Description = "Active" },
                new tblTournamentStatus { Id = tournamentStatusId[2], Description = "Completed" },
                new tblTournamentStatus { Id = tournamentStatusId[3], Description = "Cancelled" }
            };
            modelBuilder.Entity<tblTournamentStatus>().HasData(tournamentStatuses);
        }
        private void CreateWallet(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < walletId.Length; i++)
            {
                walletId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblWallet>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Balance).IsRequired();
                entity.Property(e => e.PendingEarnings).IsRequired();
                entity.Property(e => e.LifetimeEarnings).IsRequired();
                entity.Property(e => e.LastUpdated).IsRequired();
                entity.HasOne(e => e.Player)
                .WithOne(p => p.Wallet)
                .HasForeignKey<tblWallet>(e => e.PlayerId);
            });
            List<tblWallet> wallets = new()
            {
                new tblWallet
                {
                    Id = walletId[0],
                    PlayerId = playerId[0],
                    Balance = 100,
                    PendingEarnings = 20,
                    LifetimeEarnings = 500,
                    LastUpdated = DateTime.Now
                },
                new tblWallet
                {
                    Id = walletId[1],
                    PlayerId = playerId[1],
                    Balance = 50,
                    PendingEarnings = 10,
                    LifetimeEarnings = 200,
                    LastUpdated = DateTime.Now
                }
            };
            modelBuilder.Entity<tblWallet>().HasData(wallets);
        }
        private void CreateZipBracket(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < zipBracketId.Length; i++)
            {
                zipBracketId[i] = Guid.NewGuid();
            }
            modelBuilder.Entity<tblZipBracket>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.MinZip).IsRequired();
                entity.Property(e => e.MaxZip).IsRequired();
                entity.HasMany(e => e.PlayerIds)
                .WithOne(p => p.ZipBracket)
                .HasForeignKey(e => e.ZipBracketId).OnDelete(DeleteBehavior.Restrict);
            });
            List<tblZipBracket> zipBrackets = new()
            {
                new tblZipBracket { Id = zipBracketId[0], Description = "10000-10099", MinZip = 10000, MaxZip = 10099 },
                new tblZipBracket { Id = zipBracketId[1], Description = "10100-10199", MinZip = 10100, MaxZip = 10199 },
                new tblZipBracket { Id = zipBracketId[2], Description = "10200-10299", MinZip = 10200, MaxZip = 10299 },
                new tblZipBracket { Id = zipBracketId[3], Description = "10300-10399", MinZip = 10300, MaxZip = 10399 },
                new tblZipBracket { Id = zipBracketId[4], Description = "10400-10499", MinZip = 10400, MaxZip = 10499 },
                new tblZipBracket { Id = zipBracketId[5], Description = "10500-10599", MinZip = 10500, MaxZip = 10599 },
                new tblZipBracket { Id = zipBracketId[6], Description = "10600-10699", MinZip = 10600, MaxZip = 10699 },
                new tblZipBracket { Id = zipBracketId[7], Description = "10700-10799", MinZip = 10700, MaxZip = 10799 },
                new tblZipBracket { Id = zipBracketId[8], Description = "10800-10899", MinZip = 10800, MaxZip = 10899 },
                new tblZipBracket { Id = zipBracketId[9], Description = "10900-10999", MinZip = 10900, MaxZip = 10999 },
                new tblZipBracket { Id = zipBracketId[10], Description = "11000-11099", MinZip = 11000, MaxZip = 11099 },
                new tblZipBracket { Id = zipBracketId[11], Description = "11100-11199", MinZip = 11100, MaxZip = 11199 },

            };
            modelBuilder.Entity<tblZipBracket>().HasData(zipBrackets);
        }
    }
}
