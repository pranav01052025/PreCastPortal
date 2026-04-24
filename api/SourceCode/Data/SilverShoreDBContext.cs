using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Models;
using SourceCode.Models;
using SourceCode.Models.ActivityLogs;
using SourceCode.Models.Assets;
using SourceCode.Models.Authentication;
using SourceCode.Models.Checklist;
using SourceCode.Models.ContactHub;
using SourceCode.Models.Defect;
using SourceCode.Models.Documents;
using SourceCode.Models.DoorSchedule;
using SourceCode.Models.HardwareSet;
using SourceCode.Models.Log;
using SourceCode.Models.Project;
using SourceCode.Models.Quotation;
using SourceCode.Models.Settings;



namespace SourceCode.Data
{
    public class SilverShoreDBContext : DbContext
    {

        public SilverShoreDBContext(DbContextOptions<SilverShoreDBContext> options) : base(options) 
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
            
        
        public DbSet<Users> Users { get; set; }
        public DbSet<UserPassword> UserPasswords { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserType> UserTypes { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<RevitLoginMaster> RevitLoginMasters { get; set; }
        public DbSet<BuildMaster> BuildMasters { get; set; }

      
        public DbSet<Project> Projects { get; set; }
        public DbSet<BuildingType> BuildingTypes { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<GeographicalLocation> GeographicalLocations { get; set; }
        public DbSet<ProjectStage> ProjectStages { get; set; }
        public DbSet<ProjectAuthorization> ProjectAuthorizations { get; set; }
        public DbSet<ProjectUserMapping> ProjectUserMappings { get; set; }
        public DbSet<ProjectUserAssignment> ProjectUserAssignments { get; set; }
        public DbSet<ProjectHierarchyMaster> ProjectHierarchyMasters { get; set; }
        public DbSet<ProjectStatusMaster> ProjectStatusMasters { get; set; }

 
        public DbSet<ActivityLog> ActivityLogs { get; set; }
     
        public DbSet<SettingsMaster> SettingsMasters { get; set; }
  
        
        public DbSet<LogMaster> LogMaster { get; set; }

       
        public DbSet<CompanyContact> CompanyContact { get; set; }
        public DbSet<Industry> Industry { get; set; }
        public DbSet<JobTitle> JobTitle { get; set; }

        
        public DbSet<LoginImages> LoginImages { get; set; }
        public DbSet<LoginTokens> LoginTokens { get; set; }

        public DbSet<Checklist> Checklist { get; set; }
        public DbSet<CheckListItems> ChecklistItems { get; set; }
        public DbSet<ChecklistCategory> ChecklistCategory { get; set; }
        public DbSet<ChecklistItemOptions> ChecklistItemOptions { get; set; }
        public DbSet<ChecklistItemMapping> ChecklistItemMapping { get; set; }


        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetCategory> AssetCategories { get; set; }
        public DbSet<AssetSubCategory> AssetSubCategories { get; set; }
        public DbSet<AssetTypes> AssetTypes { get; set; }
        public DbSet<tasks> tasks { get; set; }

        public DbSet<Defect> Defects { get; set; }
        public DbSet<CorrectiveAction> CorrectiveActions { get; set; }
        public DbSet<DefectAttachment> DefectAttachments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Defect -> CorrectiveActions relationship
            modelBuilder.Entity<Defect>()
                .HasMany(d => d.CorrectiveActions)
                .WithOne()
                .HasForeignKey(c => c.DefectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure DefectAttachment -> Defect relationship
            modelBuilder.Entity<DefectAttachment>()
                .HasOne(d => d.Defect)
                .WithMany(p => p.DefectAttachments)
                .HasForeignKey(d => d.DefectId);
        }
    }
}

