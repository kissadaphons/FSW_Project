using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

public class PSDeclarationController : Controller
{
    private readonly IWebHostEnvironment _env;

    public PSDeclarationController(IWebHostEnvironment env)
    {
        _env = env;
    }

    // Legacy actions
    public IActionResult Index() => View();
    public IActionResult SelectType() => View();
    public IActionResult CreateProcessing() => View();
    public IActionResult CreateDeclaration() => View();
    public IActionResult CreatePreProcessing() => View();

    // OP-01
    public IActionResult OperatorDashboard() => View();

    // OP-02: RMBS1 NoPS Request
    public IActionResult Rmbs1NoPsRequest() => View();

    // OP-03: RMBS1 NoPS List
    public IActionResult Rmbs1NoPsList() => View();

    // OP-04: RMBS1 PS Request
    public IActionResult Rmbs1PsRequest() => View();

    // OP-05: RMBS1 PS Change Request
    public IActionResult Rmbs1PsChangeRequest() => View();

    // OP-06: RMBS1 PS Production
    public IActionResult Rmbs1PsProduction() => View();

    // OP-07: RMBS2 List
    public IActionResult Rmbs2List() => View();

    // OP-08: P1P2 Trade
    public IActionResult P1P2Trade() => View();

    // OP-09: Yield Request
    public IActionResult YieldRequest() => View();

    // OP-10: Certificate Request
    public IActionResult CertificateRequest() => View();

    // OP-11: Certificate Track
    public IActionResult CertificateTrack() => View();

    // OP-12: Certificate Search
    public IActionResult CertificateSearch() => View();

    // OP-13: Certificate Amend
    public IActionResult CertificateAmend() => View();

    // OP-14: Certificate Reissue
    public IActionResult CertificateReissue() => View();

    // OP-15: Certificate Cancel
    public IActionResult CertificateCancel() => View();

    // OP-16: Return Weight Request
    public IActionResult ReturnWeightRequest() => View();

    // OP-17: Scrap Trade
    public IActionResult ScrapTrade() => View();

    // OP-18: Traceability Tree
    public IActionResult TraceabilityTree() => View();

    // --- Officer Screens (OF-01 to OF-23) ---

    // OF-01: Officer Dashboard
    public IActionResult OfficerDashboard() => View();

    // OF-02: RMBS1 PS Review
    public IActionResult OfficerRmbs1PsReview() => View();

    // OF-03: RMBS1 PS Approve
    public IActionResult OfficerRmbs1PsApprove() => View();

    // OF-04: RMBS1 PS Change/Cancel
    public IActionResult OfficerRmbs1PsChangeCancel() => View();

    // OF-05: Yield Review
    public IActionResult OfficerYieldReview() => View();

    // OF-06: P1/P2 Inspection
    public IActionResult OfficerP1P2Inspection() => View();

    // OF-07: Traceability Tree (Officer)
    public IActionResult OfficerTraceabilityTree() => View();

    // OF-08: Certificate Register
    public IActionResult OfficerCertRegister() => View();

    // OF-09: Certificate Prepare
    public IActionResult OfficerCertPrepare() => View();

    // OF-10: Certificate Sign Flow
    public IActionResult OfficerCertSignFlow() => View();

    // OF-11: Certificate Post-Release
    public IActionResult OfficerCertPostRelease() => View();

    // OF-12: Certificate Search (Officer)
    public IActionResult OfficerCertSearch() => View();

    // OF-13: Certificate Amend Review
    public IActionResult OfficerCertAmendReview() => View();

    // OF-14: Certificate Reissue Review
    public IActionResult OfficerCertReissueReview() => View();

    // OF-15: Certificate Cancel Review
    public IActionResult OfficerCertCancelReview() => View();

    // OF-16: Return Weight Review
    public IActionResult OfficerReturnWeightReview() => View();

    // OF-17: Certificate Permission Search
    public IActionResult OfficerCertPermissionSearch() => View();

    // OF-18: Self Certificate Search
    public IActionResult OfficerSelfCertSearch() => View();

    // OF-19: Reports
    public IActionResult OfficerReports() => View();

    // OF-20: User Audit Search
    public IActionResult OfficerUserAuditSearch() => View();

    // OF-21: Access and Pending
    public IActionResult OfficerAccessAndPending() => View();

    // OF-22: Registration Compliance
    public IActionResult OfficerRegistrationCompliance() => View();

    // OF-23: Intake Template Config
    public IActionResult OfficerIntakeTemplateConfig() => View();
}
