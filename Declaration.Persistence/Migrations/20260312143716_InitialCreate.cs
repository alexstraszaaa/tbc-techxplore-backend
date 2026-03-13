using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Declaration.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CapitalLedgerEntry",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OpeningBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Increase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Decrease = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CapitalLedgerEntry", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxIdentificationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActivityType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NaceCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoanLedgerEntry",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OpeningBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Increase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IncreaseFromRevaluation = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Decrease = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DecreaseFromRevaluation = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanLedgerEntry", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaxDeclarations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxDeclarations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaxDeclarations_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuditBasedTaxReduction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    TaxDemandNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxDemandDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AuditedTaxableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditBasedTaxReduction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditBasedTaxReduction_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ExcessRepresentationExpense",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    ActualRepresentationExpense = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AnnualSalaryFund = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AnnualRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExcessRepresentationExpense", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExcessRepresentationExpense_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FreeSupplyAndShortages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    InventoryAndFixedAssetShortage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OtherFreeSupplyOrCashTransfer = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FreeSupplyAndShortages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FreeSupplyAndShortages_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GamblingTaxComputation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    OnlineCasino_ForeignPlayerStakesMinusWinnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OnlineTotalizator_DomesticStakes = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MachineSalon_StakesMinusWinnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OnlineCasino_ForeignPlayerNet = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OnlineTotalizator_ForeignPlayerNet = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GamblingTaxComputation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GamblingTaxComputation_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LoanAndCapitalLedger",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    LoansGrantedId = table.Column<int>(type: "int", nullable: false),
                    LoansReceivedId = table.Column<int>(type: "int", nullable: false),
                    CompanyCapitalId = table.Column<int>(type: "int", nullable: false),
                    CapitalInOtherCompanyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanAndCapitalLedger", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoanAndCapitalLedger_CapitalLedgerEntry_CapitalInOtherCompanyId",
                        column: x => x.CapitalInOtherCompanyId,
                        principalTable: "CapitalLedgerEntry",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LoanAndCapitalLedger_CapitalLedgerEntry_CompanyCapitalId",
                        column: x => x.CompanyCapitalId,
                        principalTable: "CapitalLedgerEntry",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LoanAndCapitalLedger_LoanLedgerEntry_LoansGrantedId",
                        column: x => x.LoansGrantedId,
                        principalTable: "LoanLedgerEntry",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LoanAndCapitalLedger_LoanLedgerEntry_LoansReceivedId",
                        column: x => x.LoansReceivedId,
                        principalTable: "LoanLedgerEntry",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LoanAndCapitalLedger_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NonBusinessExpenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    UndocumentedExpense = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpenseWithoutBusinessPurpose = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OtherNonBusinessExpense = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NonBusinessExpenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NonBusinessExpenses_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OldSystemTaxCredit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    TaxableDividendAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxPaidInOldSystem = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NetProfitInOldSystem = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SharesTransferredInLieuOfDividend = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OldSystemTaxCredit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OldSystemTaxCredit_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OldSystemTaxCreditCorrection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    CorrectedPeriodMonth = table.Column<int>(type: "int", nullable: false),
                    CorrectedPeriodYear = table.Column<int>(type: "int", nullable: false),
                    PreviouslyClaimed_Line25_1 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PreviousPeriod_Line16_1_1 = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OldSystemTaxCreditCorrection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OldSystemTaxCreditCorrection_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PaymentsToExemptParties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    DebtSecurityPurchaseFromExemptParty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PenaltyPaidToExemptParty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdvancePaidToExemptParty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LoanOrClaimAcquisitionFromExemptParty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ClaimTransferLossToExemptParty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CapitalContributionOrSharePurchaseInNonResident = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LoanToIndividualOrNonResidentPartner = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BankLoanToQualifyingPartner = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentsToExemptParties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentsToExemptParties_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProfitDistribution",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    DividendFromPreReformEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DividendAfterSpecialStatusLoss = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DividendFromInternationalCompanyStatus = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DividendFromInvestmentCompanyToNonResident = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PermanentEstablishmentProfitWithdrawal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TransferPricing_RelatedParty_MarketPriceExceedsRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TransferPricing_RelatedParty_ExpenseExceedsMarketPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TransferPricing_ExemptParty_MarketPriceExceedsRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TransferPricing_ExemptParty_ExpenseExceedsMarketPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TransferPricing_ControlledTransactionCorrection = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfitDistribution", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfitDistribution_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaxComputation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaxDeclarationId = table.Column<int>(type: "int", nullable: false),
                    TaxRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalTaxableBase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExemptDistributions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreditFromOldSystem = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreditFromForeignTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreditFromArticle309 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RecoveredFromSecurityOrClaimSale = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RecoveredFromLoanOrAdvanceReturn = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RecoveredFromDepositGuaranteeRelease = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RecoveredFromAuditCorrection = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxComputation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaxComputation_TaxDeclarations_TaxDeclarationId",
                        column: x => x.TaxDeclarationId,
                        principalTable: "TaxDeclarations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TransferPricingAdjustments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfitDistributionId = table.Column<int>(type: "int", nullable: false),
                    RelatedParty_MarketPriceExceedsRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RelatedParty_ExpenseExceedsMarketPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExemptParty_MarketPriceExceedsRevenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExemptParty_ExpenseExceedsMarketPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ControlledTransactionCorrection = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferPricingAdjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransferPricingAdjustments_ProfitDistribution_ProfitDistributionId",
                        column: x => x.ProfitDistributionId,
                        principalTable: "ProfitDistribution",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditBasedTaxReduction_TaxDeclarationId",
                table: "AuditBasedTaxReduction",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExcessRepresentationExpense_TaxDeclarationId",
                table: "ExcessRepresentationExpense",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FreeSupplyAndShortages_TaxDeclarationId",
                table: "FreeSupplyAndShortages",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GamblingTaxComputation_TaxDeclarationId",
                table: "GamblingTaxComputation",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanAndCapitalLedger_CapitalInOtherCompanyId",
                table: "LoanAndCapitalLedger",
                column: "CapitalInOtherCompanyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanAndCapitalLedger_CompanyCapitalId",
                table: "LoanAndCapitalLedger",
                column: "CompanyCapitalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanAndCapitalLedger_LoansGrantedId",
                table: "LoanAndCapitalLedger",
                column: "LoansGrantedId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanAndCapitalLedger_LoansReceivedId",
                table: "LoanAndCapitalLedger",
                column: "LoansReceivedId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanAndCapitalLedger_TaxDeclarationId",
                table: "LoanAndCapitalLedger",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NonBusinessExpenses_TaxDeclarationId",
                table: "NonBusinessExpenses",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OldSystemTaxCredit_TaxDeclarationId",
                table: "OldSystemTaxCredit",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OldSystemTaxCreditCorrection_TaxDeclarationId",
                table: "OldSystemTaxCreditCorrection",
                column: "TaxDeclarationId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentsToExemptParties_TaxDeclarationId",
                table: "PaymentsToExemptParties",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProfitDistribution_TaxDeclarationId",
                table: "ProfitDistribution",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaxComputation_TaxDeclarationId",
                table: "TaxComputation",
                column: "TaxDeclarationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaxDeclarations_CompanyId",
                table: "TaxDeclarations",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_TransferPricingAdjustments_ProfitDistributionId",
                table: "TransferPricingAdjustments",
                column: "ProfitDistributionId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditBasedTaxReduction");

            migrationBuilder.DropTable(
                name: "ExcessRepresentationExpense");

            migrationBuilder.DropTable(
                name: "FreeSupplyAndShortages");

            migrationBuilder.DropTable(
                name: "GamblingTaxComputation");

            migrationBuilder.DropTable(
                name: "LoanAndCapitalLedger");

            migrationBuilder.DropTable(
                name: "NonBusinessExpenses");

            migrationBuilder.DropTable(
                name: "OldSystemTaxCredit");

            migrationBuilder.DropTable(
                name: "OldSystemTaxCreditCorrection");

            migrationBuilder.DropTable(
                name: "PaymentsToExemptParties");

            migrationBuilder.DropTable(
                name: "TaxComputation");

            migrationBuilder.DropTable(
                name: "TransferPricingAdjustments");

            migrationBuilder.DropTable(
                name: "CapitalLedgerEntry");

            migrationBuilder.DropTable(
                name: "LoanLedgerEntry");

            migrationBuilder.DropTable(
                name: "ProfitDistribution");

            migrationBuilder.DropTable(
                name: "TaxDeclarations");

            migrationBuilder.DropTable(
                name: "Companies");
        }
    }
}
