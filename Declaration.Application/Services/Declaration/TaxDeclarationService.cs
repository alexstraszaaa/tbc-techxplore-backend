using Declaration.Application.DTOs.Declarations;
using Declaration.Application.DTOs.Declarations.Audit;
using Declaration.Application.DTOs.Declarations.ManualInputs;
using Declaration.Application.Exceptions;
using Declaration.Application.Interfaces.Banking;
using Declaration.Application.Interfaces.Repositories;
using Declaration.Application.Interfaces.Services.Declaration;
using Declaration.Application.Interfaces.Services.Tax;
using Declaration.Domain.Entity;
using Declaration.Domain.Entity.Attachments.Appendix1;
using Declaration.Domain.Entity.Attachments.Appendix1.Part5;
using Declaration.Domain.Entity.Attachments.Appendix3;
using Declaration.Domain.Enums;
using Mapster;


namespace Declaration.Application.Services.Declaration
{
    public class TaxDeclarationService : ITaxDeclarationService
    {
        private readonly ITaxDeclarationRepository _declarationRepo;
        private readonly ICompanyRepository _companyRepo;
        private readonly IDeclarationCalculationService _calculator;
        private readonly IBankingDataService _bankingData;

        public TaxDeclarationService(
        ITaxDeclarationRepository declarationRepo,
        ICompanyRepository companyRepo,
        IDeclarationCalculationService calculator,
        IBankingDataService bankingData)
        {
            _declarationRepo = declarationRepo;
            _companyRepo = companyRepo;
            _calculator = calculator;
            _bankingData = bankingData;
        }

        public async Task<DeclarationSummaryResponse> CreateAsync(
            int companyId, CreateDeclarationRequest request, CancellationToken ct = default
        )
        {
            var company = await _companyRepo.GetByIdAsync(companyId, ct)
           ?? throw new NotFoundException($"Company {companyId} not found.");

            if (await _declarationRepo.ExistsAsync(companyId, request.Month, request.Year, ct))
                throw new ConflictException(
                    $"Declaration for {request.Month}/{request.Year} already exists.");

            var declaration = new TaxDeclaration
            {
                CompanyId = companyId,
                Company = company,
                Month = request.Month,
                Year = request.Year,
                Status = DeclarationStatus.Draft,
                CreatedAt = DateTime.UtcNow,

                ProfitDistribution = new ProfitDistribution(),
                NonBusinessExpenses = new NonBusinessExpenses(),
                PaymentsToExemptParties = new PaymentsToExemptParties(),
                FreeSupplyAndShortages = new FreeSupplyAndShortages(),
                ExcessRepresentationExpense = new ExcessRepresentationExpense(),
                LoanAndCapitalLedger = new LoanAndCapitalLedger
                {
                    LoansGranted = new LoanLedgerEntry(),
                    LoansReceived = new LoanLedgerEntry(),
                    CompanyCapital = new CapitalLedgerEntry(),
                    CapitalInOtherCompany = new CapitalLedgerEntry()
                }
            };

            await _declarationRepo.AddAsync(declaration, ct);
            return declaration.Adapt<DeclarationSummaryResponse>();
        }

    public async Task<DeclarationDetailResponse?> GetByIdAsync(
        int id, CancellationToken ct = default)
        {
            var declaration = await _declarationRepo.GetByIdWithAllSectionsAsync(id, ct);
            return declaration is null ? null : declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<IReadOnlyList<DeclarationSummaryResponse>> GetByCompanyAsync(
            int companyId, int page, int pageSize, CancellationToken ct = default)
        {
            if (!await _companyRepo.ExistsAsync(companyId, ct))
            {
                throw new NotFoundException($"Company {companyId} not found.");
            }
            var declarations = await _declarationRepo.GetByCompanyAsync(companyId, page, pageSize, ct);
            return declarations.Adapt<IReadOnlyList<DeclarationSummaryResponse>>();
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var declaration = await _declarationRepo.GetByIdAsync(id, ct);
            if (declaration is null)
            {
                throw new NotFoundException($"Declaration {id} not found.");
            }
            else if (declaration.Status == DeclarationStatus.Submitted)
            {
                throw new InvalidOperationException("Cannot delete a submitted declaration.");

            }
            await _declarationRepo.DeleteAsync(id, ct);
        }

        // Section updates

        public async Task<DeclarationDetailResponse> UpdateProfitDistributionAsync(
            int declarationId, UpdateProfitDistributionRequest request, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);
            request.Adapt(declaration.ProfitDistribution!);

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> UpdateNonBusinessExpensesAsync(
            int declarationId, UpdateNonBusinessExpensesRequest request, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);
            request.Adapt(declaration.NonBusinessExpenses!);

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> UpdatePaymentsToExemptPartiesAsync(
            int declarationId, UpdatePaymentsToExemptPartiesRequest request, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);
            request.Adapt(declaration.PaymentsToExemptParties!);

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> UpdateFreeSupplyAndShortagesAsync(
            int declarationId, UpdateFreeSupplyAndShortagesRequest request, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);
            request.Adapt(declaration.FreeSupplyAndShortages!);

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> UpdateExcessRepresentationExpenseAsync(
            int declarationId, UpdateExcessRepresentationExpenseRequest request, CancellationToken ct = default)
        {
            // salary fund or revenue must be positive if expense exists
            if (request.ActualRepresentationExpense > 0 &&
                request.AnnualSalaryFund == 0 &&
                request.AnnualRevenue == 0)
            {
                throw new InvalidOperationException(
                    "AnnualSalaryFund or AnnualRevenue must be provided when representation expense exists.");
            }

            var declaration = await LoadOrThrowAsync(declarationId, ct);

            declaration.ExcessRepresentationExpense!.ActualRepresentationExpense = request.ActualRepresentationExpense;
            declaration.ExcessRepresentationExpense!.AnnualSalaryFund = request.AnnualSalaryFund;
            declaration.ExcessRepresentationExpense!.AnnualRevenue = request.AnnualRevenue;

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> UpdateLoanAndCapitalLedgerAsync(
            int declarationId, UpdateLoanAndCapitalLedgerRequest request, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);
            var ledger = declaration.LoanAndCapitalLedger!;

            request.LoansGranted.Adapt(ledger.LoansGranted);
            request.LoansReceived.Adapt(ledger.LoansReceived);
            request.CompanyCapital.Adapt(ledger.CompanyCapital);
            request.CapitalInOtherCompany.Adapt(ledger.CapitalInOtherCompany);

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> UpdateOldSystemTaxCreditAsync(
        int declarationId, UpdateOldSystemTaxCreditRequest request, CancellationToken ct = default)
        {
            // prevent division by zero in CreditableAmount
            if (request.NetProfitInOldSystem <= request.SharesTransferredInLieuOfDividend)
            {
                throw new InvalidOperationException(
                    "NetProfitInOldSystem must exceed SharesTransferredInLieuOfDividend.");
            }
                
            var declaration = await LoadOrThrowAsync(declarationId, ct);

            declaration.OldSystemTaxCredit ??= new OldSystemTaxCredit
            { TaxDeclarationId = declaration.Id };

            declaration.OldSystemTaxCredit.TaxPaidInOldSystem = request.TaxPaidInOldSystem;
            declaration.OldSystemTaxCredit.NetProfitInOldSystem = request.NetProfitInOldSystem;
            declaration.OldSystemTaxCredit.SharesTransferredInLieuOfDividend = request.SharesTransferredInLieuOfDividend;

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        // prevent duplicate period correction
        public async Task<DeclarationDetailResponse> AddOldSystemTaxCreditCorrectionAsync(
            int declarationId, AddOldSystemTaxCreditCorrectionRequest request, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);

            bool duplicatePeriod = declaration.OldSystemTaxCreditCorrections.Any(c =>
                c.CorrectedPeriodMonth == request.CorrectedPeriodMonth &&
                c.CorrectedPeriodYear == request.CorrectedPeriodYear);
            if (duplicatePeriod)
            {
                throw new ConflictException(
                    $"Correction for {request.CorrectedPeriodMonth}/{request.CorrectedPeriodYear} already exists.");
            }

            declaration.OldSystemTaxCreditCorrections.Add(new OldSystemTaxCreditCorrection
            {
                TaxDeclarationId = declaration.Id,
                CorrectedPeriodMonth = request.CorrectedPeriodMonth,
                CorrectedPeriodYear = request.CorrectedPeriodYear,
                PreviouslyClaimed_Line25_1 = request.PreviouslyClaimed_Line25_1,
                PreviousPeriod_Line16_1_1 = request.PreviousPeriod_Line16_1_1
            });

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> RemoveOldSystemTaxCreditCorrectionAsync(
            int declarationId, int correctionId, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);

            var correction = declaration.OldSystemTaxCreditCorrections
                .FirstOrDefault(c => c.Id == correctionId)
                ?? throw new NotFoundException($"Correction {correctionId} not found.");

            declaration.OldSystemTaxCreditCorrections.Remove(correction);

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> UpdateGamblingTaxComputationAsync(
            int declarationId, UpdateGamblingTaxComputationRequest request, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);

            declaration.GamblingTaxComputation ??= new GamblingTaxComputation
            { TaxDeclarationId = declaration.Id };

            var g = declaration.GamblingTaxComputation;
            g.OnlineCasino_ForeignPlayerStakesMinusWinnings = request.OnlineCasino_ForeignPlayerStakesMinusWinnings;
            g.OnlineTotalizator_DomesticStakes = request.OnlineTotalizator_DomesticStakes;
            g.MachineSalon_StakesMinusWinnings = request.MachineSalon_StakesMinusWinnings;
            g.OnlineCasino_ForeignPlayerNet = request.OnlineCasino_ForeignPlayerNet;
            g.OnlineTotalizator_ForeignPlayerNet = request.OnlineTotalizator_ForeignPlayerNet;

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> UpdateAuditBasedTaxReductionAsync(
        UpdateAuditBasedTaxReductionRequest request, CancellationToken ct = default)
        {
            // date cannot be in the future
            if (request.TaxDemandDate > DateTime.UtcNow)
            {
                throw new InvalidOperationException("TaxDemandDate cannot be in the future.");
            }
                var declaration = await LoadOrThrowAsync(request.DeclarationId, ct);

            declaration.AuditBasedTaxReduction ??= new AuditBasedTaxReduction
            { TaxDeclarationId = declaration.Id };

            declaration.AuditBasedTaxReduction.TaxDemandNumber = request.TaxDemandNumber;
            declaration.AuditBasedTaxReduction.TaxDemandDate = request.TaxDemandDate;
            declaration.AuditBasedTaxReduction.AuditedTaxableAmount = request.AuditedTaxableAmount;

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> UpdateManualTaxInputsAsync(
            int declarationId, UpdateTaxComputationManualInputsRequest request, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);

            declaration.TaxComputation ??= new TaxComputation
            { TaxDeclarationId = declaration.Id };

            var t = declaration.TaxComputation;
            t.ExemptDistributions = request.ExemptDistributions;
            t.CreditFromForeignTax = request.CreditFromForeignTax;
            t.RecoveredFromSecurityOrClaimSale = request.RecoveredFromSecurityOrClaimSale;
            t.RecoveredFromLoanOrAdvanceReturn = request.RecoveredFromLoanOrAdvanceReturn;
            t.RecoveredFromDepositGuaranteeRelease = request.RecoveredFromDepositGuaranteeRelease;
            t.RecoveredFromAuditCorrection = request.RecoveredFromAuditCorrection;

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        // Calculate

        public async Task<DeclarationDetailResponse> CalculateAsync(
            int declarationId, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);

            ValidateRequiredSections(declaration);

            declaration.TaxComputation = _calculator.Calculate(declaration);

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        // Submit

        public async Task<DeclarationDetailResponse> SubmitAsync(
            int declarationId, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);

            if (declaration.TaxComputation is null)
                throw new InvalidOperationException(
                    "Declaration must be calculated before submitting.");

            if (declaration.Status == DeclarationStatus.Submitted)
                throw new InvalidOperationException("Declaration is already submitted.");

            declaration.Status = DeclarationStatus.Submitted;

            await _declarationRepo.UpdateAsync(declaration, ct);
            return declaration.Adapt<DeclarationDetailResponse>();
        }

        public async Task<DeclarationDetailResponse> PrefillFromBankDataAsync(
            int declarationId, CancellationToken ct = default)
        {
            var declaration = await LoadOrThrowAsync(declarationId, ct);

            var profitTask = _bankingData.ExtractProfitDistributionAsync(
                declaration.CompanyId, declaration.Month, declaration.Year, ct);
            var paymentsTask = _bankingData.ExtractPaymentsToExemptPartiesAsync(
                declaration.CompanyId, declaration.Month, declaration.Year, ct);
            var ledgerTask = _bankingData.ExtractLoanAndCapitalLedgerAsync(
                declaration.CompanyId, declaration.Month, declaration.Year, ct);

            var annualRevenue = await _bankingData.ExtractAnnualRevenueAsync(declaration.CompanyId, declaration.Year, ct);
            var annualSalary = await _bankingData.ExtractAnnualSalaryFundAsync(declaration.CompanyId, declaration.Year, ct);
            var actualRep = await _bankingData.ExtractActualRepresentationExpenseAsync(declaration.CompanyId, declaration.Year, ct);
            var nonBusiness = await _bankingData.ExtractNonBusinessExpensesAsync(declaration.CompanyId, declaration.Month, declaration.Year, ct);


            await Task.WhenAll(profitTask, paymentsTask, ledgerTask);

            var profit = await profitTask;
            var payments = await paymentsTask;
            var ledger = await ledgerTask;

            if (profit is not null)
            {
                await UpdateProfitDistributionAsync(declarationId, profit, ct);
            }

            if (payments is not null)
            {
                await UpdatePaymentsToExemptPartiesAsync(declarationId, payments, ct);
            }

            if (ledger is not null)
            {
                await UpdateLoanAndCapitalLedgerAsync(declarationId, ledger, ct);
            }

            if (nonBusiness is not null)
            {
                await UpdateNonBusinessExpensesAsync(declaration.Id, nonBusiness, ct);
            }

            if (annualRevenue is not null || annualSalary is not null || actualRep is not null)
            {
                var cur = declaration.ExcessRepresentationExpense!;
                await UpdateExcessRepresentationExpenseAsync(
                    declarationId,
                    new UpdateExcessRepresentationExpenseRequest(
                        ActualRepresentationExpense: actualRep ?? cur.ActualRepresentationExpense,
                        AnnualSalaryFund: annualSalary ?? cur.AnnualSalaryFund,
                        AnnualRevenue: annualRevenue ?? cur.AnnualRevenue),
                    ct);
            }

            return await GetByIdAsync(declarationId, ct)
                ?? throw new NotFoundException($"Declaration {declarationId} not found.");
        }


        // Private helpers

        private async Task<TaxDeclaration> LoadOrThrowAsync(
            int declarationId, CancellationToken ct)
        {
            var declaration = await _declarationRepo
                .GetByIdWithAllSectionsAsync(declarationId, ct)
                ?? throw new NotFoundException($"Declaration {declarationId} not found.");

            if (declaration.Status == DeclarationStatus.Submitted)
                throw new InvalidOperationException("Cannot modify a submitted declaration.");

            return declaration;
        }

        private static void ValidateRequiredSections(TaxDeclaration declaration)
        {
            if (declaration.ProfitDistribution is null)
                throw new InvalidOperationException("ProfitDistribution section is required.");
            if (declaration.NonBusinessExpenses is null)
                throw new InvalidOperationException("NonBusinessExpenses section is required.");
            if (declaration.PaymentsToExemptParties is null)
                throw new InvalidOperationException("PaymentsToExemptParties section is required.");
            if (declaration.FreeSupplyAndShortages is null)
                throw new InvalidOperationException("FreeSupplyAndShortages section is required.");
            if (declaration.ExcessRepresentationExpense is null)
                throw new InvalidOperationException("ExcessRepresentationExpense section is required.");
            if (declaration.LoanAndCapitalLedger is null)
                throw new InvalidOperationException("LoanAndCapitalLedger section is required.");
        }
    }
}
