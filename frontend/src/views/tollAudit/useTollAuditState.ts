import { useState } from 'react';
import {
  ElectronicTollBoothDto,
  CreateTollBoothCommand,
  TollTagDto,
  RegisterTollTagCommand,
  VehicleTagAssignmentDto,
  AssignTagToVehicleCommand,
  TollCrossingEventDto,
  ReconcileTollCrossingCommand,
  TollDiscrepancyAuditDto,
  ResolveDiscrepancyCommand,
  TollConcessionaireStatementDto,
  CreateConcessionaireStatementCommand,
  TollAuditKpisDto,
} from '../../types/modular-engine';

export type TollAuditTab = 'crossings' | 'discrepancies' | 'booths' | 'tags' | 'statements';

export const useTollAuditState = () => {
  const [activeTab, setActiveTab] = useState<TollAuditTab>('crossings');
  const [loading, setLoading] = useState<boolean>(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [kpis, setKpis] = useState<TollAuditKpisDto | null>(null);
  const [booths, setBooths] = useState<ElectronicTollBoothDto[]>([]);
  const [tags, setTags] = useState<TollTagDto[]>([]);
  const [assignments, setAssignments] = useState<VehicleTagAssignmentDto[]>([]);
  const [crossings, setCrossings] = useState<TollCrossingEventDto[]>([]);
  const [discrepancies, setDiscrepancies] = useState<TollDiscrepancyAuditDto[]>([]);
  const [statements, setStatements] = useState<TollConcessionaireStatementDto[]>([]);

  const [filterCrossingStatus, setFilterCrossingStatus] = useState<string>('');
  const [filterEconomicNumber, setFilterEconomicNumber] = useState<string>('');

  const [showBoothModal, setShowBoothModal] = useState<boolean>(false);
  const [editingBooth, setEditingBooth] = useState<ElectronicTollBoothDto | null>(null);
  const [showTagModal, setShowTagModal] = useState<boolean>(false);
  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [showImportModal, setShowImportModal] = useState<boolean>(false);
  const [showReconcileCrossingModal, setShowReconcileCrossingModal] = useState<boolean>(false);
  const [reconcilingCrossing, setReconcilingCrossing] = useState<TollCrossingEventDto | null>(null);
  const [showResolveDiscrepancyModal, setShowResolveDiscrepancyModal] = useState<boolean>(false);
  const [resolvingDiscrepancy, setResolvingDiscrepancy] = useState<TollDiscrepancyAuditDto | null>(null);
  const [showStatementModal, setShowStatementModal] = useState<boolean>(false);
  const [showReconcileStatementModal, setShowReconcileStatementModal] = useState<boolean>(false);
  const [reconcilingStatement, setReconcilingStatement] = useState<TollConcessionaireStatementDto | null>(null);

  const [boothForm, setBoothForm] = useState<CreateTollBoothCommand>({
    code: '',
    name: '',
    sctName: '',
    concessionaireProviderId: 0,
    providerName: '',
    routeType: '',
    standardAxleClass: '',
    rate2Axles: 0,
    rate3Axles: 0,
    rate4Axles: 0,
    rate5Axles: 0,
    rate6Axles: 0,
    rate7Axles: 0,
    rate8Axles: 0,
    rate9Axles: 0,
    taxRate: 0,
    latitude: 0,
    longitude: 0,
    comments: '',
  });

  const [tagForm, setTagForm] = useState<RegisterTollTagCommand>({
    tagNumber: '',
    provider: 'IAVE',
    serialNumber: '',
    initialBalance: 0,
    comments: '',
  });

  const [assignForm, setAssignForm] = useState<AssignTagToVehicleCommand>({
    vehicleId: 0,
    economicNumber: '',
    vehiclePlate: '',
    tagId: 0,
    tagNumber: '',
    tagProvider: 'IAVE',
    comments: '',
  });

  const [importJsonText, setImportJsonText] = useState<string>('');

  const [reconcileCrossingForm, setReconcileCrossingForm] = useState<ReconcileTollCrossingCommand>({
    crossingId: 0,
    tripAssignmentId: 0,
    tripFolio: '',
    driverId: 0,
    driverName: '',
    authorizedAxleClass: '',
    gpsStatus: 'Matched',
    notes: '',
  });

  const [resolveDiscrepancyForm, setResolveDiscrepancyForm] = useState<ResolveDiscrepancyCommand>({
    discrepancyId: 0,
    resolution: 'OperatorDeduction',
    settlementFolio: '',
    notes: '',
  });

  const [statementForm, setStatementForm] = useState<CreateConcessionaireStatementCommand>({
    providerId: 0,
    providerName: '',
    statementFolio: '',
    statementDateUtc: new Date().toISOString().substring(0, 10),
    invoiceUuid: '',
    totalGrossAmount: 0,
    totalVatAmount: 0,
    totalNetAmount: 0,
    crossingCount: 0,
    notes: '',
  });

  const [reconcileStatementForm, setReconcileStatementForm] = useState<{
    invoiceUuid: string;
    notes: string;
  }>({
    invoiceUuid: '',
    notes: '',
  });

  return {
    activeTab, setActiveTab,
    loading, setLoading,
    errorMsg, setErrorMsg,
    successMsg, setSuccessMsg,
    kpis, setKpis,
    booths, setBooths,
    tags, setTags,
    assignments, setAssignments,
    crossings, setCrossings,
    discrepancies, setDiscrepancies,
    statements, setStatements,
    filterCrossingStatus, setFilterCrossingStatus,
    filterEconomicNumber, setFilterEconomicNumber,
    showBoothModal, setShowBoothModal,
    editingBooth, setEditingBooth,
    showTagModal, setShowTagModal,
    showAssignModal, setShowAssignModal,
    showImportModal, setShowImportModal,
    showReconcileCrossingModal, setShowReconcileCrossingModal,
    reconcilingCrossing, setReconcilingCrossing,
    showResolveDiscrepancyModal, setShowResolveDiscrepancyModal,
    resolvingDiscrepancy, setResolvingDiscrepancy,
    showStatementModal, setShowStatementModal,
    showReconcileStatementModal, setShowReconcileStatementModal,
    reconcilingStatement, setReconcilingStatement,
    boothForm, setBoothForm,
    tagForm, setTagForm,
    assignForm, setAssignForm,
    importJsonText, setImportJsonText,
    reconcileCrossingForm, setReconcileCrossingForm,
    resolveDiscrepancyForm, setResolveDiscrepancyForm,
    statementForm, setStatementForm,
    reconcileStatementForm, setReconcileStatementForm,
  };
};

export type TollAuditState = ReturnType<typeof useTollAuditState>;
