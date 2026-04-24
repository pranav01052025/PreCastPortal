using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class removeProjectInvoiceMastertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CategoryMappings");

            migrationBuilder.DropTable(
                name: "CompanyPresetMasters");

            migrationBuilder.Sql("DROP TABLE IF EXISTS \"DoorCategories\";");

            migrationBuilder.Sql("DROP TABLE IF EXISTS \"DoorGroupDatas\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"DoorGroupMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"DoorMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"DoorParameters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"DoorScheduleMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"DoorToFloorMappings\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"FloorMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"HardwareSetDetails\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"HardwareSetMappings\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"HardwareSetMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"HardwareSetToFloorMappings\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"InspectionResults\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"JobOrderDetails\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"JobOrderMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"MoodboardMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"ProductCategories\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"ProductLocations\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"ProductMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"ProjectInvoiceMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"ProjectQuestionMasters\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"ProjectQuestions\";");
            migrationBuilder.Sql("DROP TABLE IF EXISTS \"TaskMasters\";");

           
            //migrationBuilder.AddColumn<string>(
            //    name: "CountryCode",
            //    table: "Users",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<bool>(
            //    name: "DocReadFlag",
            //    table: "Users",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<bool>(
            //    name: "IsReject",
            //    table: "Users",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<string>(
            //    name: "RoleName",
            //    table: "UserRoles",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "DocumentType",
            //    table: "UserDocumentMasters",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "ScheduleRevision",
            //    table: "UserDocumentMasters",
            //    type: "integer",
            //    nullable: false,
            //    defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "QuotationType",
                table: "QuotationMasters",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "QuotationId",
                table: "QuotationMasters",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            //migrationBuilder.AddColumn<bool>(
            //    name: "ArchitectQuotationFlag",
            //    table: "QuotationMasters",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<string>(
            //    name: "BaseQuotationNo",
            //    table: "QuotationMasters",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "BccMail",
            //    table: "QuotationMasters",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CcMail",
            //    table: "QuotationMasters",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "ContractorCompanyId",
            //    table: "QuotationMasters",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<double>(
            //    name: "ConversionRate",
            //    table: "QuotationMasters",
            //    type: "double precision",
            //    nullable: false,
            //    defaultValue: 0.0);

            //migrationBuilder.AddColumn<bool>(
            //    name: "CopiedQuotation",
            //    table: "QuotationMasters",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<string>(
            //    name: "Currency",
            //    table: "QuotationMasters",
            //    type: "text",
            //    nullable: false,
            //    defaultValue: "");

            //migrationBuilder.AddColumn<bool>(
            //    name: "IsSuperseded",
            //    table: "QuotationMasters",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<bool>(
            //    name: "NewRevisionFlag",
            //    table: "QuotationMasters",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<int>(
            //    name: "QuotationDoorCount",
            //    table: "QuotationMasters",
            //    type: "integer",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<double>(
            //    name: "QuotationValue",
            //    table: "QuotationMasters",
            //    type: "double precision",
            //    nullable: true);

            //migrationBuilder.AddColumn<bool>(
            //    name: "ShowDoorListing",
            //    table: "QuotationMasters",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<bool>(
            //    name: "ShowOtherScopeDoorFlag",
            //    table: "QuotationMasters",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<string>(
            //    name: "SuffixCode",
            //    table: "QuotationMasters",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AlterColumn<string>(
            //    name: "ProjectId",
            //    table: "QuotationHardwareSetDetails",
            //    type: "text",
            //    nullable: true,
            //    oldClrType: typeof(string),
            //    oldType: "text");

            //migrationBuilder.AddColumn<string>(
            //    name: "Color",
            //    table: "QuotationHardwareSetDetails",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "HardwareSetName",
            //    table: "QuotationHardwareSetDetails",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "Remarks",
            //    table: "QuotationHardwareSetDetails",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<bool>(
            //    name: "RetailFlag",
            //    table: "ProjectStatusMasters",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<string>(
            //    name: "ConstructionProject",
            //    table: "Projects",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "DoorCount",
            //    table: "Projects",
            //    type: "integer",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<string>(
            //    name: "LatestQuotationNo",
            //    table: "Projects",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<double>(
            //    name: "ProjectValue",
            //    table: "Projects",
            //    type: "double precision",
            //    nullable: false,
            //    defaultValue: 0.0);

            //migrationBuilder.AddColumn<bool>(
            //    name: "RetailFlag",
            //    table: "Projects",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<bool>(
            //    name: "RevitUpload",
            //    table: "Projects",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<string>(
            //    name: "UserUploads",
            //    table: "Projects",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CurrencySymbol",
            //    table: "Currencies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CountryMobileCode",
            //    table: "Countries",
            //    type: "text",
            //    nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RecBy",
                table: "Companies",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            //migrationBuilder.AddColumn<string>(
            //    name: "Address",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "AnnualRevenue",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CCLandlineNo1",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CCLandlineNo2",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CCMobileNo1",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CCMobileNo2",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CityID",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CompanyDescription",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CompanyEmail",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CountryID",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "CurrencyID",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "GovernmentAgency",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "IndustryID",
            //    table: "Companies",
            //    type: "text",
            //    nullable: false,
            //    defaultValue: "");

            //migrationBuilder.AddColumn<bool>(
            //    name: "IsActive",
            //    table: "Companies",
            //    type: "boolean",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<string>(
            //    name: "LandlineNo1",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "LandlineNo2",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "MobileNo1",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "MobileNo2",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "NoteForCompetitor",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "Owner",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "URL",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "ZipCode",
            //    table: "Companies",
            //    type: "text",
            //    nullable: true);

            //migrationBuilder.CreateTable(
            //    name: "CompanyContact",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        CompanyContactID = table.Column<string>(type: "text", nullable: false),
            //        CompanyID = table.Column<string>(type: "text", nullable: false),
            //        JobTitleID = table.Column<string>(type: "text", nullable: false),
            //        ContactName = table.Column<string>(type: "text", nullable: false),
            //        Address = table.Column<string>(type: "text", nullable: true),
            //        CountryID = table.Column<string>(type: "text", nullable: true),
            //        CityID = table.Column<string>(type: "text", nullable: true),
            //        ZipCode = table.Column<string>(type: "text", nullable: true),
            //        CCLandlineNo1 = table.Column<string>(type: "text", nullable: true),
            //        LandlineNo1 = table.Column<string>(type: "text", nullable: true),
            //        CCLandlineNo2 = table.Column<string>(type: "text", nullable: true),
            //        LandlineNo2 = table.Column<string>(type: "text", nullable: true),
            //        CCMobileNo1 = table.Column<string>(type: "text", nullable: true),
            //        MobileNo1 = table.Column<string>(type: "text", nullable: true),
            //        CCMobileNo2 = table.Column<string>(type: "text", nullable: true),
            //        MobileNo2 = table.Column<string>(type: "text", nullable: true),
            //        EmailID = table.Column<string>(type: "text", nullable: true),
            //        UserId = table.Column<string>(type: "text", nullable: true),
            //        IsActive = table.Column<bool>(type: "boolean", nullable: false),
            //        RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecBy = table.Column<string>(type: "text", nullable: true),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_CompanyContact", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Industry",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        IndustryID = table.Column<string>(type: "text", nullable: false),
            //        IndustryName = table.Column<string>(type: "text", nullable: false),
            //        IndustryDetails = table.Column<string>(type: "text", nullable: false),
            //        IsActive = table.Column<bool>(type: "boolean", nullable: false),
            //        RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecBy = table.Column<string>(type: "text", nullable: true),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Industry", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "IsoQuotationMasters",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        ProjectId = table.Column<string>(type: "text", nullable: false),
            //        ScheduleRevision = table.Column<int>(type: "integer", nullable: false),
            //        QuotationId = table.Column<string>(type: "text", nullable: false),
            //        QuotationNo = table.Column<string>(type: "text", nullable: false),
            //        QuotationRevision = table.Column<int>(type: "integer", nullable: false),
            //        QuotationBy = table.Column<string>(type: "text", nullable: false),
            //        RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
            //        RecBy = table.Column<string>(type: "text", nullable: true),
            //        ReviewedBy = table.Column<string>(type: "text", nullable: true),
            //        DraftNumber = table.Column<int>(type: "integer", nullable: false),
            //        INT_Number = table.Column<int>(type: "integer", nullable: false),
            //        EXT_Number = table.Column<int>(type: "integer", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_IsoQuotationMasters", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "JobTitle",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        JobTitleID = table.Column<string>(type: "text", nullable: false),
            //        JobTitleName = table.Column<string>(type: "text", nullable: false),
            //        JobTitleDetails = table.Column<string>(type: "text", nullable: false),
            //        IsActive = table.Column<bool>(type: "boolean", nullable: false),
            //        RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecBy = table.Column<string>(type: "text", nullable: true),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_JobTitle", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "LoginImages",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        Name = table.Column<string>(type: "text", nullable: true),
            //        Address = table.Column<string>(type: "text", nullable: true),
            //        Path = table.Column<string>(type: "text", nullable: true),
            //        RecBy = table.Column<string>(type: "text", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_LoginImages", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "LoginTokens",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        UserId = table.Column<string>(type: "text", nullable: false),
            //        Token = table.Column<string>(type: "text", nullable: false),
            //        Email = table.Column<string>(type: "text", nullable: false),
            //        RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_LoginTokens", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "LogMaster",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        LogMessage = table.Column<string>(type: "text", nullable: false),
            //        ProjectId = table.Column<string>(type: "text", nullable: false),
            //        ScheduleRevision = table.Column<int>(type: "integer", nullable: false),
            //        CreatedBy = table.Column<string>(type: "text", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_LogMaster", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "ProductFinishMaster",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        ProductFinishName = table.Column<string>(type: "text", nullable: false),
            //        ProductFinishCode = table.Column<string>(type: "text", nullable: false),
            //        RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
            //        RecBy = table.Column<string>(type: "text", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_ProductFinishMaster", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "QuotationDoors",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        ProjectId = table.Column<string>(type: "text", nullable: true),
            //        ScheduleRevision = table.Column<int>(type: "integer", nullable: false),
            //        QuotationId = table.Column<string>(type: "text", nullable: false),
            //        QuotationRevision = table.Column<int>(type: "integer", nullable: false),
            //        HardwareSetId = table.Column<string>(type: "text", nullable: true),
            //        DoorId = table.Column<string>(type: "text", nullable: true),
            //        RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
            //        RecBy = table.Column<string>(type: "text", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_QuotationDoors", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "QuotationDownloads",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        ProjectId = table.Column<string>(type: "text", nullable: false),
            //        QuotationId = table.Column<string>(type: "text", nullable: false),
            //        QuotationNo = table.Column<string>(type: "text", nullable: false),
            //        QuotationRevision = table.Column<int>(type: "integer", nullable: false),
            //        ScheduleRevision = table.Column<int>(type: "integer", nullable: false),
            //        DownloadedBy = table.Column<string>(type: "text", nullable: false),
            //        DownloadedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_QuotationDownloads", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "QuotationHardwareSetProductDetails",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        QuotationId = table.Column<string>(type: "text", nullable: false),
            //        QuotationRevision = table.Column<int>(type: "integer", nullable: false),
            //        HardwareSetId = table.Column<string>(type: "text", nullable: true),
            //        HardwareSetRevision = table.Column<int>(type: "integer", nullable: true),
            //        ProductId = table.Column<string>(type: "text", nullable: true),
            //        Quantity = table.Column<string>(type: "text", nullable: true),
            //        PriceInAED = table.Column<string>(type: "text", nullable: true),
            //        ProductComment = table.Column<string>(type: "text", nullable: true),
            //        RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
            //        RecBy = table.Column<string>(type: "text", nullable: true),
            //        IsDeleted = table.Column<bool>(type: "boolean", nullable: true),
            //        CategorySequence = table.Column<int>(type: "integer", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_QuotationHardwareSetProductDetails", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "QuotationReleased",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        ProjectId = table.Column<string>(type: "text", nullable: false),
            //        QuotationNo = table.Column<string>(type: "text", nullable: false),
            //        QuotationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
            //        QuotationBy = table.Column<string>(type: "text", nullable: false),
            //        Company = table.Column<string>(type: "text", nullable: false),
            //        ReleasedStatus = table.Column<string>(type: "text", nullable: false),
            //        RevisionNo = table.Column<string>(type: "text", nullable: false),
            //        EmailStatus = table.Column<string>(type: "text", nullable: false),
            //        RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
            //        EmailStatusFlag = table.Column<bool>(type: "boolean", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_QuotationReleased", x => x.Id);
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyContact");

            migrationBuilder.DropTable(
                name: "Industry");

            migrationBuilder.DropTable(
                name: "IsoQuotationMasters");

            migrationBuilder.DropTable(
                name: "JobTitle");

            migrationBuilder.DropTable(
                name: "LoginImages");

            migrationBuilder.DropTable(
                name: "LoginTokens");

            migrationBuilder.DropTable(
                name: "LogMaster");

            migrationBuilder.DropTable(
                name: "ProductFinishMaster");

            migrationBuilder.DropTable(
                name: "QuotationDoors");

            migrationBuilder.DropTable(
                name: "QuotationDownloads");

            migrationBuilder.DropTable(
                name: "QuotationHardwareSetProductDetails");

            migrationBuilder.DropTable(
                name: "QuotationReleased");

            migrationBuilder.DropColumn(
                name: "CountryCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DocReadFlag",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsReject",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "RoleName",
                table: "UserRoles");

            migrationBuilder.DropColumn(
                name: "DocumentType",
                table: "UserDocumentMasters");

            migrationBuilder.DropColumn(
                name: "ScheduleRevision",
                table: "UserDocumentMasters");

            migrationBuilder.DropColumn(
                name: "ArchitectQuotationFlag",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "BaseQuotationNo",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "BccMail",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "CcMail",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "ContractorCompanyId",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "ConversionRate",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "CopiedQuotation",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "IsSuperseded",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "NewRevisionFlag",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "QuotationDoorCount",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "QuotationValue",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "ShowDoorListing",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "ShowOtherScopeDoorFlag",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "SuffixCode",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "QuotationHardwareSetDetails");

            migrationBuilder.DropColumn(
                name: "HardwareSetName",
                table: "QuotationHardwareSetDetails");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "QuotationHardwareSetDetails");

            migrationBuilder.DropColumn(
                name: "RetailFlag",
                table: "ProjectStatusMasters");

            migrationBuilder.DropColumn(
                name: "ConstructionProject",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "DoorCount",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "LatestQuotationNo",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ProjectValue",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "RetailFlag",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "RevitUpload",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "UserUploads",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CurrencySymbol",
                table: "Currencies");

            migrationBuilder.DropColumn(
                name: "CountryMobileCode",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "AnnualRevenue",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CCLandlineNo1",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CCLandlineNo2",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CCMobileNo1",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CCMobileNo2",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CityID",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanyDescription",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CompanyEmail",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CountryID",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CurrencyID",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "GovernmentAgency",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IndustryID",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "LandlineNo1",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "LandlineNo2",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "MobileNo1",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "MobileNo2",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "NoteForCompetitor",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "Owner",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "URL",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "ZipCode",
                table: "Companies");

            //migrationBuilder.RenameColumn(
            //    name: "ShowVATFlag",
            //    table: "QuotationMasters",
            //    newName: "ShowOutOfScopeDoorFlag");

            migrationBuilder.AlterColumn<string>(
                name: "QuotationType",
                table: "QuotationMasters",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "QuotationId",
                table: "QuotationMasters",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProjectId",
                table: "QuotationHardwareSetDetails",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RecBy",
                table: "Companies",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "CategoryMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: true),
                    CategoryName = table.Column<string>(type: "text", nullable: true),
                    CompanyId = table.Column<string>(type: "text", nullable: true),
                    MappingParameter = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryMappings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CompanyPresetMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: true),
                    CategoryName = table.Column<string>(type: "text", nullable: true),
                    CompanyId = table.Column<string>(type: "text", nullable: false),
                    MappingParameter = table.Column<string>(type: "text", nullable: true),
                    PresetName = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyPresetMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DoorCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: true),
                    CategoryName = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DoorGroupDatas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AccessControl = table.Column<string>(type: "text", nullable: true),
                    AcousticRating = table.Column<string>(type: "text", nullable: true),
                    AssignedHardwareSet = table.Column<string>(type: "text", nullable: true),
                    Category1 = table.Column<string>(type: "text", nullable: true),
                    Category10 = table.Column<string>(type: "text", nullable: true),
                    Category2 = table.Column<string>(type: "text", nullable: true),
                    Category3 = table.Column<string>(type: "text", nullable: true),
                    Category4 = table.Column<string>(type: "text", nullable: true),
                    Category5 = table.Column<string>(type: "text", nullable: true),
                    Category6 = table.Column<string>(type: "text", nullable: true),
                    Category7 = table.Column<string>(type: "text", nullable: true),
                    Category8 = table.Column<string>(type: "text", nullable: true),
                    Category9 = table.Column<string>(type: "text", nullable: true),
                    Comment = table.Column<string>(type: "text", nullable: true),
                    CommentFlag = table.Column<bool>(type: "boolean", nullable: false),
                    DoorComponentId = table.Column<string>(type: "text", nullable: true),
                    DoorGroupId = table.Column<string>(type: "text", nullable: true),
                    DoorHeight = table.Column<string>(type: "text", nullable: true),
                    DoorId = table.Column<string>(type: "text", nullable: true),
                    DoorLocation = table.Column<string>(type: "text", nullable: true),
                    DoorMaterial = table.Column<string>(type: "text", nullable: true),
                    DoorName = table.Column<string>(type: "text", nullable: true),
                    DoorThickness = table.Column<string>(type: "text", nullable: true),
                    DoorType = table.Column<string>(type: "text", nullable: true),
                    DoorWidth = table.Column<string>(type: "text", nullable: true),
                    FireRating = table.Column<string>(type: "text", nullable: true),
                    FloorId = table.Column<string>(type: "text", nullable: true),
                    FrameMaterial = table.Column<string>(type: "text", nullable: true),
                    FromRoom = table.Column<string>(type: "text", nullable: true),
                    HardwareSetAssignedFloor = table.Column<string>(type: "text", nullable: true),
                    HardwareSetName = table.Column<string>(type: "text", nullable: true),
                    IsHSApproved = table.Column<bool>(type: "boolean", nullable: false),
                    Location_X = table.Column<double>(type: "double precision", nullable: true),
                    Location_Y = table.Column<double>(type: "double precision", nullable: true),
                    Location_Z = table.Column<double>(type: "double precision", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    SSTC_AC = table.Column<string>(type: "text", nullable: true),
                    SSTC_ACO = table.Column<string>(type: "text", nullable: true),
                    SSTC_FR = table.Column<string>(type: "text", nullable: true),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: true),
                    Scope = table.Column<bool>(type: "boolean", nullable: false),
                    ToRoom = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorGroupDatas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DoorGroupMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorGroupId = table.Column<string>(type: "text", nullable: false),
                    DoorGroupName = table.Column<string>(type: "text", nullable: true),
                    DoorGroupRevision = table.Column<int>(type: "integer", nullable: true),
                    HardwareSetId = table.Column<string>(type: "text", nullable: true),
                    HardwareSetName = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: true),
                    SplitRemark = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorGroupMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DoorMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorComponentId = table.Column<string>(type: "text", nullable: true),
                    DoorGroupId = table.Column<string>(type: "text", nullable: true),
                    DoorId = table.Column<string>(type: "text", nullable: false),
                    DoorName = table.Column<string>(type: "text", nullable: true),
                    DoorRevision = table.Column<int>(type: "integer", nullable: true),
                    FloorId = table.Column<string>(type: "text", nullable: true),
                    FromRoom = table.Column<string>(type: "text", nullable: true),
                    Location_X = table.Column<double>(type: "double precision", nullable: true),
                    Location_Y = table.Column<double>(type: "double precision", nullable: true),
                    Location_Z = table.Column<double>(type: "double precision", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: true),
                    ToRoom = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DoorParameters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorId = table.Column<string>(type: "text", nullable: false),
                    ParameterName = table.Column<string>(type: "text", nullable: true),
                    ParameterValue = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorParameters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DoorScheduleMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorScheduleName = table.Column<string>(type: "text", nullable: true),
                    ProjectID = table.Column<string>(type: "text", nullable: true),
                    QualificationNotes = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RevisionDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorScheduleMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DoorToFloorMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorComponentId = table.Column<string>(type: "text", nullable: true),
                    FloorName = table.Column<string>(type: "text", nullable: true),
                    Location_X = table.Column<double>(type: "double precision", nullable: true),
                    Location_Y = table.Column<double>(type: "double precision", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorToFloorMappings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FloorMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FloorHeight = table.Column<double>(type: "double precision", nullable: true),
                    FloorId = table.Column<string>(type: "text", nullable: false),
                    FloorName = table.Column<string>(type: "text", nullable: true),
                    FloorPlanImage = table.Column<byte[]>(type: "bytea", nullable: true),
                    FloorRevision = table.Column<int>(type: "integer", nullable: true),
                    FloorWidth = table.Column<double>(type: "double precision", nullable: true),
                    Offset_X = table.Column<double>(type: "double precision", nullable: true),
                    Offset_Y = table.Column<double>(type: "double precision", nullable: true),
                    OpenedUserId = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Scale = table.Column<double>(type: "double precision", nullable: true),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FloorMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HardwareSetDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategorySequence = table.Column<int>(type: "integer", nullable: true),
                    HardwareSetDetailsId = table.Column<string>(type: "text", nullable: false),
                    HardwareSetId = table.Column<string>(type: "text", nullable: true),
                    HardwareSetRevision = table.Column<int>(type: "integer", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: true),
                    PriceInAED = table.Column<string>(type: "text", nullable: true),
                    ProductComment = table.Column<string>(type: "text", nullable: true),
                    ProductId = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareSetDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HardwareSetMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorGroupId = table.Column<string>(type: "text", nullable: true),
                    HardwareSetId = table.Column<string>(type: "text", nullable: true),
                    HardwareSetRevision = table.Column<int>(type: "integer", nullable: false),
                    OptionNumber = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareSetMappings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HardwareSetMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApproveFlag = table.Column<bool>(type: "boolean", nullable: false),
                    BaseHardwareSetId = table.Column<string>(type: "text", nullable: true),
                    Color = table.Column<string>(type: "text", nullable: true),
                    CommentFlag = table.Column<bool>(type: "boolean", nullable: false),
                    HardwareSetId = table.Column<string>(type: "text", nullable: false),
                    HardwareSetName = table.Column<string>(type: "text", nullable: true),
                    HardwareSetRevision = table.Column<int>(type: "integer", nullable: false),
                    InternalNotes = table.Column<string>(type: "text", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: true),
                    NotUsedByArchinetTeamFlag = table.Column<bool>(type: "boolean", nullable: false),
                    OptionNumber = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    ReviewComments = table.Column<string>(type: "text", nullable: true),
                    SubmitFlag = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareSetMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HardwareSetToFloorMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorGroupId = table.Column<string>(type: "text", nullable: true),
                    FloorName = table.Column<string>(type: "text", nullable: true),
                    HardwareSetId = table.Column<string>(type: "text", nullable: true),
                    IsApproved = table.Column<bool>(type: "boolean", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareSetToFloorMappings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InspectionResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionResult = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionResults", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobOrderDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobOrderRevision = table.Column<int>(type: "integer", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: true),
                    ProductCode = table.Column<string>(type: "text", nullable: true),
                    ProductId = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobOrderDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobOrderMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Consultant = table.Column<string>(type: "text", nullable: true),
                    Contractor = table.Column<string>(type: "text", nullable: true),
                    Details = table.Column<string>(type: "text", nullable: true),
                    InspectionResult = table.Column<string>(type: "text", nullable: true),
                    InstallationResponsible = table.Column<string>(type: "text", nullable: true),
                    JobOrderNumber = table.Column<string>(type: "text", nullable: false),
                    JobOrderRevision = table.Column<int>(type: "integer", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    RequiredDeliveryDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false),
                    Subcontractor = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobOrderMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MoodboardMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EntityId = table.Column<string>(type: "text", nullable: false),
                    ProductId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MoodboardMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryId = table.Column<string>(type: "text", nullable: false),
                    CategoryName = table.Column<string>(type: "text", nullable: true),
                    CategorySequence = table.Column<int>(type: "integer", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductLocations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LocationFrom = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductLocations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryId = table.Column<string>(type: "text", nullable: true),
                    CategorySequence = table.Column<int>(type: "integer", nullable: true),
                    IsActivate = table.Column<bool>(type: "boolean", nullable: false),
                    PriceInAED = table.Column<string>(type: "text", nullable: true),
                    ProductCode = table.Column<string>(type: "text", nullable: true),
                    ProductDescription = table.Column<string>(type: "text", nullable: true),
                    ProductId = table.Column<string>(type: "text", nullable: false),
                    ProductImage = table.Column<byte[]>(type: "bytea", nullable: true),
                    ProductName = table.Column<string>(type: "text", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectInvoiceMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Currency = table.Column<string>(type: "text", nullable: true),
                    InvoiceAmount = table.Column<double>(type: "double precision", nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    InvoiceDetails = table.Column<string>(type: "text", nullable: true),
                    InvoiceNumber = table.Column<string>(type: "text", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectInvoiceMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectQuestionMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    Question = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    SavedAnswer = table.Column<bool>(type: "boolean", nullable: false),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectQuestionMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectQuestions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Question = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectQuestions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaskMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignTo = table.Column<string>(type: "text", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    EndTask = table.Column<bool>(type: "boolean", nullable: true),
                    FileName = table.Column<string>(type: "text", nullable: true),
                    IsScheduled = table.Column<bool>(type: "boolean", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Reminder = table.Column<int>(type: "integer", nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    TaskId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskMasters", x => x.Id);
                });
        }
    }
}
