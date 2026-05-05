using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NonoRivals.BL.Models.Puzzles;
using NonoRivals.PL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;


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
        public virtual DbSet<tblClue> tblClues { get; set; }
        public virtual DbSet<tblDifficulty> tblDifficulties { get; set; }
        public virtual DbSet<tblFakePaymentProfile> tblFakePaymentProfiles { get; set; }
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
            CreateFakePaymentProfile(modelBuilder);
            CreateGrid(modelBuilder);
            CreatePuzzle(modelBuilder);
            CreatePuzzleStorage(modelBuilder);
            CreateWallet(modelBuilder);
            CreateSubscription(modelBuilder);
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
                entity.Property(e => e.League).IsRequired();
                entity.HasIndex(e => new { e.AgeBracketId, e.ZipBracketId, e.League }).IsUnique();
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
                new tblAgeZipBracket { Id = ageZipBracketId[0], AgeBracketId = ageBracketId[2], ZipBracketId = zipBracketId[2], League = 0 },
                new tblAgeZipBracket { Id = ageZipBracketId[1], AgeBracketId = ageBracketId[1], ZipBracketId = zipBracketId[0], League = 0 },
                new tblAgeZipBracket { Id = ageZipBracketId[2], AgeBracketId = ageBracketId[3], ZipBracketId = zipBracketId[1], League = 0 }
            };
            modelBuilder.Entity<tblAgeZipBracket>().HasData(ageZipBrackets);
        }
        private void CreateCell(ModelBuilder modelBuilder)
        {
            // tblCell is now represented as an owned type inside tblGrid (no separate Id/GridId properties).
            // Cell seeding is handled in CreateGrid using OwnsMany.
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
                entity.HasOne<tblGrid>()
                    .WithMany()
                    .HasForeignKey(e => e.GridId)
                    .OnDelete(DeleteBehavior.Cascade).IsRequired();
                // Values is stored as a comma-separated string in the DB
                entity.Property(e => e.Values)
                    .HasConversion(
                        v => string.Join(',', v),
                        s => string.IsNullOrEmpty(s) ? new List<int>() : s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList())
                    .HasColumnType("text")
                    .IsRequired();
                // Composite index for efficient lookups
                entity.HasIndex(e => new { e.GridId, e.ClueType, e.Index }).IsUnique();
            });
            // Use integers for ClueType (e.g. 0 = Row, 1 = Column)
            const int Row = 0;
            const int Column = 1;
            List<tblClue> clues = new List<tblClue>
            {
                new tblClue { Id = clueId[0], GridId = gridId[0], ClueType = Row, Index = 0, Values = new List<int>{1} },
                new tblClue { Id = clueId[1], GridId = gridId[0], ClueType = Row, Index = 1, Values = new List<int>{1} },
                new tblClue { Id = clueId[2], GridId = gridId[0], ClueType = Row, Index = 2, Values = new List<int>{1} },
                new tblClue { Id = clueId[3], GridId = gridId[0], ClueType = Row, Index = 3, Values = new List<int>{1} },
                new tblClue { Id = clueId[4], GridId = gridId[0], ClueType = Row, Index = 4, Values = new List<int>{1} },
                new tblClue { Id = clueId[5], GridId = gridId[0], ClueType = Row, Index = 5, Values = new List<int>{1} },
                new tblClue { Id = clueId[6], GridId = gridId[0], ClueType = Row, Index = 6, Values = new List<int>{1} },
                new tblClue { Id = clueId[7], GridId = gridId[0], ClueType = Row, Index = 7, Values = new List<int>{1} },
                new tblClue { Id = clueId[8], GridId = gridId[0], ClueType = Row, Index = 8, Values = new List<int>{1} },
                new tblClue { Id = clueId[9], GridId = gridId[0], ClueType = Row, Index = 9, Values = new List<int>{1} },

                new tblClue { Id = clueId[10], GridId = gridId[0], ClueType = Column, Index = 0, Values = new List<int>{1} },
                new tblClue { Id = clueId[11], GridId = gridId[0], ClueType = Column, Index = 1, Values = new List<int>{1} },
                new tblClue { Id = clueId[12], GridId = gridId[0], ClueType = Column, Index = 2, Values = new List<int>{1} },
                new tblClue { Id = clueId[13], GridId = gridId[0], ClueType = Column, Index = 3, Values = new List<int>{1} },
                new tblClue { Id = clueId[14], GridId = gridId[0], ClueType = Column, Index = 4, Values = new List<int>{1} },
                new tblClue { Id = clueId[15], GridId = gridId[0], ClueType = Column, Index = 5, Values = new List<int>{1} },
                new tblClue { Id = clueId[16], GridId = gridId[0], ClueType = Column, Index = 6, Values = new List<int>{1} },
                new tblClue { Id = clueId[17], GridId = gridId[0], ClueType = Column, Index = 7, Values = new List<int>{1} },
                new tblClue { Id = clueId[18], GridId = gridId[0], ClueType = Column, Index = 8, Values = new List<int>{1} },
                new tblClue { Id = clueId[19], GridId = gridId[0], ClueType = Column, Index = 9, Values = new List<int>{1} }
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
                entity.HasKey(e => e.Ids);
                entity.Property(e => e.Name).IsRequired();
            });
            List<tblDifficulty> difficulties = new List<tblDifficulty>
            {
                new tblDifficulty { Id = difficultyId[0], Ids = 1, Name = "Practice" },
                new tblDifficulty { Id = difficultyId[1], Ids = 2, Name = "Easy" },
                new tblDifficulty { Id = difficultyId[2], Ids = 3, Name = "Medium" },
                new tblDifficulty { Id = difficultyId[3], Ids = 4, Name = "Hard" }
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
                // Cells are represented as an owned collection (tblCell has no Id/GridId properties)
                entity.OwnsMany(e => e.Cells, cb =>
                {
                    cb.WithOwner().HasForeignKey("GridId");
                    cb.Property<int>("Row").IsRequired();
                    cb.Property<int>("Column").IsRequired();
                    cb.Property<int>("Value").IsRequired();
                    cb.HasKey("GridId", "Row", "Column");
                    cb.HasIndex("GridId", "Row", "Column").IsUnique();

                    // Seed the 10x10 grid for the first grid (diagonal filled = 1, others = 0)
                    cb.HasData(
                        Enumerable.Range(0, 10).SelectMany(r => Enumerable.Range(0, 10).Select(c => new
                        {
                            GridId = gridId[0],
                            Row = r,
                            Column = c,
                            Value = (r == c) ? 1 : 0
                        })).ToArray()
                    );
                });
                entity.HasOne(e => e.Difficulty)
                .WithMany(d => d.Grids)
                .HasForeignKey(e => e.DifficultyId).OnDelete(DeleteBehavior.Restrict).IsRequired();
            });
            List<tblGrid> grids = new()
            {
                new tblGrid
                {
                    Id = gridId[0],
                    DifficultyId = 1 // Practice

                },
                new tblGrid
                    {
                        Id = gridId[1],
                        DifficultyId = 2 // Easy
    
                    },
                    new tblGrid
                    {
                        Id = gridId[2],
                        DifficultyId = 3 // Medium
    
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
                entity.Property(e => e.League).IsRequired();
            });
            List<tblPlayer> players = new()
            {
                new tblPlayer
                {
                    Id = playerId[0],
                    Username = "Alpha",
                    Email = "alpha@test.com",
                    password = GetHash("hashed"),
                    BirthDate = new DateOnly(2000, 1, 1),
                    Age = 25,
                    Zip = 90210,
                    CurrentTournamentScore = 0,
                    ThemeId = 4,
                    League = 0,
                    AgeBracketId = ageBracketId[6],
                    ZipBracketId = zipBracketId[2],
                    AgeZipBracketId = ageZipBracketId[0],
                    TournamentId = tournamentId[0]
                },
                new tblPlayer
                {
                    Id = playerId[1],
                    Username = "Bravo",
                    Email = "bravo@test.com",
                    password = "hashed",
                    BirthDate = new DateOnly(2010, 5, 1),
                    Age = 15,
                    Zip = 15000,
                    CurrentTournamentScore = 0,
                    ThemeId = 1,
                    League = 0,
                    AgeBracketId = ageBracketId[3],
                    ZipBracketId = zipBracketId[0],
                    AgeZipBracketId = ageZipBracketId[0],
                    TournamentId = tournamentId[0]
                },
                new tblPlayer
                {
                    Id = playerId[2],
                    Username = "Charlie",
                    Email = "charlie@test.com",
                    password = "hashed",
                    BirthDate = new DateOnly(1985, 10, 1),
                    Age = 38,
                    Zip = 10001,
                    CurrentTournamentScore = 0,
                    ThemeId = 2,
                    League = 0,
                    AgeBracketId = ageBracketId[5],
                    ZipBracketId = zipBracketId[1],
                    AgeZipBracketId = ageZipBracketId[0],
                    TournamentId = tournamentId[0]
                }
            };
            modelBuilder.Entity<tblPlayer>().HasData(players);
        }
        private void CreateFakePaymentProfile(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tblFakePaymentProfile>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CardholderName).IsRequired();
                entity.Property(e => e.CardNumber).IsRequired();
                entity.Property(e => e.ExpirationMonth).IsRequired();
                entity.Property(e => e.ExpirationYear).IsRequired();
                entity.Property(e => e.Cvv).IsRequired();
                entity.Property(e => e.BillingZip).IsRequired();
                entity.Property(e => e.UpdatedOn).IsRequired();
                entity.HasIndex(e => e.PlayerId).IsUnique();
                entity.HasOne(e => e.Player)
                    .WithOne(p => p.FakePaymentProfile)
                    .HasForeignKey<tblFakePaymentProfile>(e => e.PlayerId);
            });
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

                entity.HasOne(e => e.Grid)
                    .WithOne()
                    .HasForeignKey<tblPuzzle>(p => p.GridId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Ignore(e => e.RowClues);
                entity.Ignore(e => e.ColumnClues);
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
            DifficultyId = 1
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

                entity.Property(e => e.DifficultyId).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();

                entity.HasOne(e => e.Player)
                    .WithMany(p => p.PuzzleStorages)
                    .HasForeignKey(e => e.PlayerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Puzzle)
                    .WithOne(p => p.PuzzleStorage)
                    .HasForeignKey<tblPuzzleStorage>(e => e.PuzzleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.PlayerId, e.DifficultyId })
                  .IsUnique()
                  .HasFilter("[IsActive] = 1");
            });

            modelBuilder.Entity<tblPuzzleStorage>().HasData(new tblPuzzleStorage
            {
                Id = puzzleStorageId[0],
                PlayerId = playerId[0],
                PuzzleId = puzzleId[0],
                DifficultyId = 1,
                IsActive = true
            });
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
                    MaxPlayers = 10,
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
                new tblZipBracket { Id = zipBracketId[0], Description = "10000-10999", MinZip = 10000, MaxZip = 10999 },
                new tblZipBracket { Id = zipBracketId[1], Description = "11000-11999", MinZip = 11000, MaxZip = 11999 },
                new tblZipBracket { Id = zipBracketId[2], Description = "12000-12999", MinZip = 12000, MaxZip = 12999 },
                new tblZipBracket { Id = zipBracketId[3], Description = "13000-13999", MinZip = 13000, MaxZip = 13999 },
                new tblZipBracket { Id = zipBracketId[4], Description = "14000-14999", MinZip = 14000, MaxZip = 14999 },
                new tblZipBracket { Id = zipBracketId[5], Description = "15000-15999", MinZip = 15000, MaxZip = 15999 },
                new tblZipBracket { Id = zipBracketId[6], Description = "16000-16999", MinZip = 16000, MaxZip = 16999 },
                new tblZipBracket { Id = zipBracketId[7], Description = "17000-17999", MinZip = 17000, MaxZip = 17999 },
                new tblZipBracket { Id = zipBracketId[8], Description = "18000-18999", MinZip = 18000, MaxZip = 18999 },
                new tblZipBracket { Id = zipBracketId[9], Description = "19000-19999", MinZip = 19000, MaxZip = 19999 },
                new tblZipBracket { Id = zipBracketId[10], Description = "20000-20999", MinZip = 20000, MaxZip = 20999 },
                new tblZipBracket { Id = zipBracketId[11], Description = "21000-21999", MinZip = 21000, MaxZip = 21999 },
                new tblZipBracket { Id = zipBracketId[12], Description = "22000-22999", MinZip = 22000, MaxZip = 22999 },
                new tblZipBracket { Id = zipBracketId[13], Description = "23000-23999", MinZip = 23000, MaxZip = 23999 },
                new tblZipBracket { Id = zipBracketId[14], Description = "24000-24999", MinZip = 24000, MaxZip = 24999 },
                new tblZipBracket { Id = zipBracketId[15], Description = "25000-25999", MinZip = 25000, MaxZip = 25999 },
                new tblZipBracket { Id = zipBracketId[16], Description = "26000-26999", MinZip = 26000, MaxZip = 26999 },
                new tblZipBracket { Id = zipBracketId[17], Description = "27000-27999", MinZip = 27000, MaxZip = 27999 },
                new tblZipBracket { Id = zipBracketId[18], Description = "28000-28999", MinZip = 28000, MaxZip = 28999 },
                new tblZipBracket { Id = zipBracketId[19], Description = "29000-29999", MinZip = 29000, MaxZip = 29999 },
                new tblZipBracket { Id = zipBracketId[20], Description = "30000-30999", MinZip = 30000, MaxZip = 30999 },
                new tblZipBracket { Id = zipBracketId[21], Description = "31000-31999", MinZip = 31000, MaxZip = 31999 },
                new tblZipBracket { Id = zipBracketId[22], Description = "32000-32999", MinZip = 32000, MaxZip = 32999 },
                new tblZipBracket { Id = zipBracketId[23], Description = "33000-33999", MinZip = 33000, MaxZip = 33999 },
                new tblZipBracket { Id = zipBracketId[24], Description = "34000-34999", MinZip = 34000, MaxZip = 34999 },
                new tblZipBracket { Id = zipBracketId[25], Description = "35000-35999", MinZip = 35000, MaxZip = 35999 },
                new tblZipBracket { Id = zipBracketId[26], Description = "36000-36999", MinZip = 36000, MaxZip = 36999 },
                new tblZipBracket { Id = zipBracketId[27], Description = "37000-37999", MinZip = 37000, MaxZip = 37999 },
                new tblZipBracket { Id = zipBracketId[28], Description = "38000-38999", MinZip = 38000, MaxZip = 38999 },
                new tblZipBracket { Id = zipBracketId[29], Description = "39000-39999", MinZip = 39000, MaxZip = 39999 },
                new tblZipBracket { Id = zipBracketId[30], Description = "40000-40999", MinZip = 40000, MaxZip = 40999 },
                new tblZipBracket { Id = zipBracketId[31], Description = "41000-41999", MinZip = 41000, MaxZip = 41999 },
                new tblZipBracket { Id = zipBracketId[32], Description = "42000-42999", MinZip = 42000, MaxZip = 42999 },
                new tblZipBracket { Id = zipBracketId[33], Description = "43000-43999", MinZip = 43000, MaxZip = 43999 },
                new tblZipBracket { Id = zipBracketId[34], Description = "44000-44999", MinZip = 44000, MaxZip = 44999 },
                new tblZipBracket { Id = zipBracketId[35], Description = "45000-45999", MinZip = 45000, MaxZip = 45999 },
                new tblZipBracket { Id = zipBracketId[36], Description = "46000-46999", MinZip = 46000, MaxZip = 46999 },
                new tblZipBracket { Id = zipBracketId[37], Description = "47000-47999", MinZip = 47000, MaxZip = 47999 },
                new tblZipBracket { Id = zipBracketId[38], Description = "48000-48999", MinZip = 48000, MaxZip = 48999 },
                new tblZipBracket { Id = zipBracketId[39], Description = "49000-49999", MinZip = 49000, MaxZip = 49999 },
                new tblZipBracket { Id = zipBracketId[40], Description = "50000-50999", MinZip = 50000, MaxZip = 50999 },
                new tblZipBracket { Id = zipBracketId[41], Description = "51000-51999", MinZip = 51000, MaxZip = 51999 },
                new tblZipBracket { Id = zipBracketId[42], Description = "52000-52999", MinZip = 52000, MaxZip = 52999 },
                new tblZipBracket { Id = zipBracketId[43], Description = "53000-53999", MinZip = 53000, MaxZip = 53999 },
                new tblZipBracket { Id = zipBracketId[44], Description = "54000-54999", MinZip = 54000, MaxZip = 54999 },
                new tblZipBracket { Id = zipBracketId[45], Description = "55000-55999", MinZip = 55000, MaxZip = 55999 },
                new tblZipBracket { Id = zipBracketId[46], Description = "56000-56999", MinZip = 56000, MaxZip = 56999 },
                new tblZipBracket { Id = zipBracketId[47], Description = "57000-57999", MinZip = 57000, MaxZip = 57999 },
                new tblZipBracket { Id = zipBracketId[48], Description = "58000-58999", MinZip = 58000, MaxZip = 58999 },
                new tblZipBracket { Id = zipBracketId[49], Description = "59000-59999", MinZip = 59000, MaxZip = 59999 },
                new tblZipBracket { Id = zipBracketId[50], Description = "60000-60999", MinZip = 60000, MaxZip = 60999 },
                new tblZipBracket { Id = zipBracketId[51], Description = "61000-61999", MinZip = 61000, MaxZip = 61999 },
                new tblZipBracket { Id = zipBracketId[52], Description = "62000-62999", MinZip = 62000, MaxZip = 62999 },
                new tblZipBracket { Id = zipBracketId[53], Description = "63000-63999", MinZip = 63000, MaxZip = 63999 },
                new tblZipBracket { Id = zipBracketId[54], Description = "64000-64999", MinZip = 64000, MaxZip = 64999 },
                new tblZipBracket { Id = zipBracketId[55], Description = "65000-65999", MinZip = 65000, MaxZip = 65999 },
                new tblZipBracket { Id = zipBracketId[56], Description = "66000-66999", MinZip = 66000, MaxZip = 66999 },
                new tblZipBracket { Id = zipBracketId[57], Description = "67000-67999", MinZip = 67000, MaxZip = 67999 },
                new tblZipBracket { Id = zipBracketId[58], Description = "68000-68999", MinZip = 68000, MaxZip = 68999 },
                new tblZipBracket { Id = zipBracketId[59], Description = "69000-69999", MinZip = 69000, MaxZip = 69999 },
                new tblZipBracket { Id = zipBracketId[60], Description = "70000-70999", MinZip = 70000, MaxZip = 70999 },
                new tblZipBracket { Id = zipBracketId[61], Description = "71000-71999", MinZip = 71000, MaxZip = 71999 },
                new tblZipBracket { Id = zipBracketId[62], Description = "72000-72999", MinZip = 72000, MaxZip = 72999 },
                new tblZipBracket { Id = zipBracketId[63], Description = "73000-73999", MinZip = 73000, MaxZip = 73999 },
                new tblZipBracket { Id = zipBracketId[64], Description = "74000-74999", MinZip = 74000, MaxZip = 74999 },
                new tblZipBracket { Id = zipBracketId[65], Description = "75000-75999", MinZip = 75000, MaxZip = 75999 },
                new tblZipBracket { Id = zipBracketId[66], Description = "76000-76999", MinZip = 76000, MaxZip = 76999 },
                new tblZipBracket { Id = zipBracketId[67], Description = "77000-77999", MinZip = 77000, MaxZip = 77999 },
                new tblZipBracket { Id = zipBracketId[68], Description = "78000-78999", MinZip = 78000, MaxZip = 78999 },
                new tblZipBracket { Id = zipBracketId[69], Description = "79000-79999", MinZip = 79000, MaxZip = 79999 },
                new tblZipBracket { Id = zipBracketId[70], Description = "80000-80999", MinZip = 80000, MaxZip = 80999 },
                new tblZipBracket { Id = zipBracketId[71], Description = "81000-81999", MinZip = 81000, MaxZip = 81999 },
                new tblZipBracket { Id = zipBracketId[72], Description = "82000-82999", MinZip = 82000, MaxZip = 82999 },
                new tblZipBracket { Id = zipBracketId[73], Description = "83000-83999", MinZip = 83000, MaxZip = 83999 },
                new tblZipBracket { Id = zipBracketId[74], Description = "84000-84999", MinZip = 84000, MaxZip = 84999 },
                new tblZipBracket { Id = zipBracketId[75], Description = "85000-85999", MinZip = 85000, MaxZip = 85999 },
                new tblZipBracket { Id = zipBracketId[76], Description = "86000-86999", MinZip = 86000, MaxZip = 86999 },
                new tblZipBracket { Id = zipBracketId[77], Description = "87000-87999", MinZip = 87000, MaxZip = 87999 },
                new tblZipBracket { Id = zipBracketId[78], Description = "88000-88999", MinZip = 88000, MaxZip = 88999 },
                new tblZipBracket { Id = zipBracketId[79], Description = "89000-89999", MinZip = 89000, MaxZip = 89999 },
                new tblZipBracket { Id = zipBracketId[80], Description = "90000-90999", MinZip = 90000, MaxZip = 90999 },
                new tblZipBracket { Id = zipBracketId[81], Description = "91000-91999", MinZip = 91000, MaxZip = 91999 },
                new tblZipBracket { Id = zipBracketId[82], Description = "92000-92999", MinZip = 92000, MaxZip = 92999 },
                new tblZipBracket { Id = zipBracketId[83], Description = "93000-93999", MinZip = 93000, MaxZip = 93999 },
                new tblZipBracket { Id = zipBracketId[84], Description = "94000-94999", MinZip = 94000, MaxZip = 94999 },
                new tblZipBracket { Id = zipBracketId[85], Description = "95000-95999", MinZip = 95000, MaxZip = 95999 },
                new tblZipBracket { Id = zipBracketId[86], Description = "96000-96999", MinZip = 96000, MaxZip = 96999 },
                new tblZipBracket { Id = zipBracketId[87], Description = "97000-97999", MinZip = 97000, MaxZip = 97999 },
                new tblZipBracket { Id = zipBracketId[88], Description = "98000-98999", MinZip = 98000, MaxZip = 98999 },
                new tblZipBracket { Id = zipBracketId[89], Description = "99000-99999", MinZip = 99000, MaxZip = 99999 },
                new tblZipBracket { Id = zipBracketId[90], Description = "00000-00999", MinZip = 00000, MaxZip = 10999 },
                new tblZipBracket { Id = zipBracketId[91], Description = "01000-01999", MinZip = 01000, MaxZip = 01999 },
                new tblZipBracket { Id = zipBracketId[92], Description = "02000-02999", MinZip = 02000, MaxZip = 02999 },
                new tblZipBracket { Id = zipBracketId[93], Description = "03000-03999", MinZip = 03000, MaxZip = 03999 },
                new tblZipBracket { Id = zipBracketId[94], Description = "04000-04999", MinZip = 04000, MaxZip = 04999 },
                new tblZipBracket { Id = zipBracketId[95], Description = "05000-05999", MinZip = 05000, MaxZip = 05999 },
                new tblZipBracket { Id = zipBracketId[96], Description = "06000-06999", MinZip = 06000, MaxZip = 06999 },
                new tblZipBracket { Id = zipBracketId[97], Description = "07000-07999", MinZip = 07000, MaxZip = 07999 },
                new tblZipBracket { Id = zipBracketId[98], Description = "08000-08999", MinZip = 08000, MaxZip = 08999 },
                new tblZipBracket { Id = zipBracketId[99], Description = "09000-09999", MinZip = 09000, MaxZip = 09999 }
            };
            modelBuilder.Entity<tblZipBracket>().HasData(zipBrackets);
        }

        private static string GetHash(string password)
        {
            var hasher = SHA1.Create();
            var hashbytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
        }
    }
}
