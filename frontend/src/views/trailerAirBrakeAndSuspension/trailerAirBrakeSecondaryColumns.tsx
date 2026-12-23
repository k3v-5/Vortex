import {
  PneumaticValveConfigDto,
  TrailerNom068CertificationDto,
} from '../../types/modular-engine';
import { VortexStatusBadge } from '../../components/vortex';

export function getValveColumns() {
  return [
    {
      header: 'Código',
      key: 'valveCode',
      render: (valve: PneumaticValveConfigDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{valve.valveCode}</span>
      ),
    },
    {
      header: 'Tipo Válvula',
      key: 'valveType',
      render: (valve: PneumaticValveConfigDto) => (
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">{valve.valveType}</span>
      ),
    },
    {
      header: 'Fabricante',
      key: 'manufacturer',
    },
    {
      header: 'No. Parte',
      key: 'partNumber',
      render: (valve: PneumaticValveConfigDto) => (
        <span className="font-mono">{valve.partNumber || '-'}</span>
      ),
    },
    {
      header: 'Presión Operativa',
      key: 'operatingPressurePsi',
      render: (valve: PneumaticValveConfigDto) => (
        <span className="font-mono">{valve.operatingPressurePsi} psi</span>
      ),
    },
    {
      header: 'Apertura Relay (Crack)',
      key: 'relayCrackPressurePsi',
      render: (valve: PneumaticValveConfigDto) => (
        <span className="font-mono">{valve.relayCrackPressurePsi} psi</span>
      ),
    },
    {
      header: 'Estatus',
      key: 'status',
      render: (valve: PneumaticValveConfigDto) => (
        <VortexStatusBadge status={valve.status} labelOverride={valve.status} />
      ),
    },
    {
      header: 'Notas',
      key: 'notes',
      render: (valve: PneumaticValveConfigDto) => (
        <span className="text-xs text-[var(--vtx-textSecondary)]">{valve.notes || '-'}</span>
      ),
    },
  ];
}

export function getCertificationColumns() {
  return [
    {
      header: 'Folio Certificado',
      key: 'certificateFolio',
      render: (cert: TrailerNom068CertificationDto) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{cert.certificateFolio}</span>
      ),
    },
    {
      header: 'Remolque',
      key: 'trailerNumber',
      render: (cert: TrailerNom068CertificationDto) => (
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">{cert.trailerNumber}</span>
      ),
    },
    {
      header: 'Calcomanía SCT',
      key: 'stickerNumber',
      render: (cert: TrailerNom068CertificationDto) => (
        <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{cert.stickerNumber}</span>
      ),
    },
    {
      header: 'Unidad Verificación',
      key: 'authorizedInspectionUnit',
    },
    {
      header: 'Puntaje Frenos',
      key: 'brakesScore',
      render: (cert: TrailerNom068CertificationDto) => (
        <span className="font-mono">{cert.brakesScore} / 100</span>
      ),
    },
    {
      header: 'Puntaje Suspensión',
      key: 'suspensionScore',
      render: (cert: TrailerNom068CertificationDto) => (
        <span className="font-mono">{cert.suspensionScore} / 100</span>
      ),
    },
    {
      header: 'Vigencia',
      key: 'expirationDate',
      render: (cert: TrailerNom068CertificationDto) => (
        <span className="text-xs">{new Date(cert.expirationDate).toLocaleDateString()}</span>
      ),
    },
    {
      header: 'Dictamen',
      key: 'isApproved',
      render: (cert: TrailerNom068CertificationDto) => (
        <VortexStatusBadge
          status={cert.isApproved ? 'APROBADO' : 'RECHAZADO'}
          labelOverride={cert.isApproved ? 'APROBADO SCT' : 'NO CUMPLE'}
        />
      ),
    },
  ];
}
