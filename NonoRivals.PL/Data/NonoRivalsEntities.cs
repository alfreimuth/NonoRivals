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
        Guid[] scoreId = new Guid[100];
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

            CreateAgeBracket(modelBuilder);
            CreateZipBracket(modelBuilder);
            CreateWallet(modelBuilder);
            CreateSubscriptionStatus(modelBuilder);
            CreateCell(modelBuilder);
            CreateClue(modelBuilder);
            CreateDifficulty(modelBuilder);
            CreatePrizeSplit(modelBuilder);
            CreateTournamentStatus(modelBuilder);
            CreateLeaderboard(modelBuilder);
            CreateAgeZipBracket(modelBuilder);          
            CreateGrid(modelBuilder);
            CreatePuzzle(modelBuilder);
            CreatePuzzleStorage(modelBuilder);
            CreateSubscription(modelBuilder);
            CreateTelemeteryEvent(modelBuilder);
            CreateTournament(modelBuilder);
            CreatePlayer(modelBuilder);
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
                .HasForeignKey(e => e.AgeBracketId).IsRequired();
                entity.HasOne(e => e.ZipBracket)
                .WithMany(zb => zb.AgeZipBrackets)
                .HasForeignKey(e => e.ZipBracketId).IsRequired();
                entity.HasMany(e => e.PlayerIds)
                .WithOne(p => p.AgeZipBracket)
                .HasForeignKey(p => p.AgeZipBracketId).OnDelete(DeleteBehavior.Restrict).IsRequired();
            });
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
                .HasForeignKey(c => c.GridId).IsRequired();
                entity.HasMany(e => e.Clues)
                .WithOne(c => c.Grid)
                .HasForeignKey(c => c.GridId)
                .IsRequired();
                entity.HasOne(e => e.Difficulty)
                .WithMany(d => d.Grids)
                .HasForeignKey(e => e.DifficultyId).IsRequired();
            });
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
                entity.HasOne(e => e.Tournament)
                .WithMany(t => t.PrizeSplits)
                .HasForeignKey(e => e.TournamentId);
            });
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
                .HasForeignKey(p => p.PuzzleStorageId).OnDelete(DeleteBehavior.Restrict);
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
                entity.Property(e => e.EndDate).IsRequired(false);
                entity.Property(e => e.HoldUntil).IsRequired(false);
                entity.HasOne(e => e.Status)
                .WithMany(s => s.Subscriptions)
                .HasForeignKey(e => e.SubscriptionStatusId);

            });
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
        }
    }
}
