import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  RegisterFileRepositoryItemRequest,
  CreateShareholderRecordRequest,
  CreateCorporateBranchBaseLocationRequest,
  CorporateFileRepositoryItemDto,
} from '../../types/modular-engine';
import { UploadCloud } from 'lucide-react';

export interface CorporateSecurityModalsPart2Props {
  showUploadModal: boolean;
  setShowUploadModal: (show: boolean) => void;
  uploadForm: RegisterFileRepositoryItemRequest;
  setUploadForm: React.Dispatch<React.SetStateAction<RegisterFileRepositoryItemRequest>>;
  handleRegisterFile: (e: React.FormEvent) => Promise<void>;

  showShareholderModal: boolean;
  setShowShareholderModal: (show: boolean) => void;
  shareholderForm: CreateShareholderRecordRequest;
  setShareholderForm: React.Dispatch<React.SetStateAction<CreateShareholderRecordRequest>>;
  handleCreateShareholder: (e: React.FormEvent) => Promise<void>;

  showBranchModal: boolean;
  setShowBranchModal: (show: boolean) => void;
  branchForm: CreateCorporateBranchBaseLocationRequest;
  setBranchForm: React.Dispatch<React.SetStateAction<CreateCorporateBranchBaseLocationRequest>>;
  handleCreateBranch: (e: React.FormEvent) => Promise<void>;

  selectedFilePreview: CorporateFileRepositoryItemDto | null;
  setSelectedFilePreview: (file: CorporateFileRepositoryItemDto | null) => void;
}

export const CorporateSecurityModalsPart2: React.FC<CorporateSecurityModalsPart2Props> = ({
  showUploadModal,
  setShowUploadModal,
  uploadForm,
  setUploadForm,
  handleRegisterFile,
  showShareholderModal,
  setShowShareholderModal,
  shareholderForm,
  setShareholderForm,
  handleCreateShareholder,
  showBranchModal,
  setShowBranchModal,
  branchForm,
  setBranchForm,
  handleCreateBranch,
  selectedFilePreview,
  setSelectedFilePreview,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showUploadModal}
        onClose={() => setShowUploadModal(false)}
        title="Registrar Archivo en Repositorio Institucional"
      >
        <form onSubmit={handleRegisterFile} className="space-y-4">
          <VortexInput
            label="Nombre del Archivo"
            required
            placeholder="Manual_Operativo_2026.pdf"
            value={uploadForm.fileName}
            onChange={(val) => setUploadForm({ ...uploadForm, fileName: val, originalFileName: val })}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label={t('Categoría')}
              value={uploadForm.category}
              onChange={(val) => setUploadForm({ ...uploadForm, category: val, isCompanyLogo: val === 'LOGO' })}
              options={[
                { value: 'DOCUMENTO_FTP', label: 'Documento FTP / Manual' },
                { value: 'LOGO', label: 'Logotipo de Empresa' },
                { value: 'EVIDENCIA', label: 'Evidencia de Unidad / POD' },
                { value: 'EXPEDIENTE', label: 'Expediente de Empleado' },
              ]}
            />
            <VortexSelect
              label="Tipo MIME"
              value={uploadForm.contentType}
              onChange={(val) => setUploadForm({ ...uploadForm, contentType: val })}
              options={[
                { value: 'application/pdf', label: 'PDF (application/pdf)' },
                { value: 'image/png', label: 'PNG (image/png)' },
                { value: 'image/jpeg', label: 'JPEG (image/jpeg)' },
                { value: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', label: 'Excel (xlsx)' },
              ]}
            />
          </div>
          <VortexInput
            label="URI o Ruta de Almacenamiento"
            required
            value={uploadForm.storagePathUri}
            onChange={(val) => setUploadForm({ ...uploadForm, storagePathUri: val })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              onClick={() => setShowUploadModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="primary"
              icon={UploadCloud}
            >
              Cargar Archivo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showShareholderModal}
        onClose={() => setShowShareholderModal(false)}
        title={t('Alta de Accionista / Socio de la Organización')}
      >
        <form onSubmit={handleCreateShareholder} className="space-y-4">
          <VortexInput
            label="Nombre Completo o Razón Social"
            required
            placeholder="Ing. Juan Pérez Morales / Grupo Financiero..."
            value={shareholderForm.shareholderName}
            onChange={(val) => setShareholderForm({ ...shareholderForm, shareholderName: val })}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('RFC')}
              required
              placeholder="RFC Fiscal"
              value={shareholderForm.taxIdRfc}
              onChange={(val) => setShareholderForm({ ...shareholderForm, taxIdRfc: val })}
            />
            <VortexInput
              label="% Participación"
              type="number"
              required
              value={shareholderForm.participationPercentage.toString()}
              onChange={(val) => setShareholderForm({ ...shareholderForm, participationPercentage: parseFloat(val) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="No. de Acciones"
              type="number"
              required
              value={shareholderForm.sharesCount.toString()}
              onChange={(val) => setShareholderForm({ ...shareholderForm, sharesCount: parseInt(val) || 0 })}
            />
            <VortexInput
              label="Capital Aportado ($)"
              type="number"
              required
              value={shareholderForm.capitalContribution.toString()}
              onChange={(val) => setShareholderForm({ ...shareholderForm, capitalContribution: parseFloat(val) || 0 })}
            />
          </div>
          <div className="pt-1">
            <VortexCheckbox
              label="Designado como Representante Legal / Apoderado"
              checked={shareholderForm.isLegalRepresentative}
              onChange={(checked) => setShareholderForm({ ...shareholderForm, isLegalRepresentative: checked })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              onClick={() => setShowShareholderModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="primary"
            >
              Guardar Accionista
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showBranchModal}
        onClose={() => setShowBranchModal(false)}
        title="Registrar Terminal / Base Operativa"
      >
        <form onSubmit={handleCreateBranch} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Código Base"
              required
              placeholder="BASE-QRO-05"
              value={branchForm.baseCode}
              onChange={(val) => setBranchForm({ ...branchForm, baseCode: val })}
            />
            <VortexSelect
              label="Zona Operativa"
              value={branchForm.operationalZone}
              onChange={(val) => setBranchForm({ ...branchForm, operationalZone: val })}
              options={[
                { value: 'NORTE', label: 'Zona Norte' },
                { value: 'BAJIO', label: 'Zona Bajío' },
                { value: 'CENTRO', label: 'Zona Centro' },
                { value: 'PACIFICO', label: 'Zona Pacífico' },
                { value: 'SURESTE', label: 'Zona Sureste' },
                { value: 'FRONTERA', label: 'Zona Fronteriza' },
              ]}
            />
          </div>
          <VortexInput
            label="Nombre de la Base"
            required
            placeholder="Terminal Logística Querétaro"
            value={branchForm.baseName}
            onChange={(val) => setBranchForm({ ...branchForm, baseName: val })}
          />
          <VortexInput
            label="Dirección Completa"
            required
            placeholder={t('Carretera Federal 57 Km 201')}
            value={branchForm.streetAddress}
            onChange={(val) => setBranchForm({ ...branchForm, streetAddress: val })}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('Ciudad')}
              required
              placeholder="Querétaro"
              value={branchForm.city}
              onChange={(val) => setBranchForm({ ...branchForm, city: val })}
            />
            <VortexInput
              label={t('Estado')}
              required
              placeholder="Querétaro"
              value={branchForm.state}
              onChange={(val) => setBranchForm({ ...branchForm, state: val })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Coordinador Responsable"
              placeholder="Ing. Coordinador..."
              value={branchForm.coordinatorName}
              onChange={(val) => setBranchForm({ ...branchForm, coordinatorName: val })}
            />
            <VortexInput
              label="Teléfono de Contacto"
              placeholder="442-100-2000"
              value={branchForm.contactPhone}
              onChange={(val) => setBranchForm({ ...branchForm, contactPhone: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              onClick={() => setShowBranchModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="primary"
            >
              Registrar Base
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {selectedFilePreview && (
        <VortexModal
          isOpen={true}
          onClose={() => setSelectedFilePreview(null)}
          title={`Detalle de Archivo: ${selectedFilePreview.fileName}`}
        >
          <div className="space-y-4">
            <div className="rounded-lg bg-[var(--vtx-bgElevated)] p-4 bg-[var(--vtx-bgCanvas)]">
              <div className="space-y-2 text-sm">
                <p><strong>{t('Código:')}</strong> {selectedFilePreview.fileCode}</p>
                <p><strong>Nombre Original:</strong> {selectedFilePreview.originalFileName}</p>
                <p><strong>MIME Type:</strong> {selectedFilePreview.contentType}</p>
                <p><strong>Tamaño:</strong> {(selectedFilePreview.fileSizeBytes / 1024).toFixed(1)} KB</p>
                <p><strong>{t('Categoría:')}</strong> {selectedFilePreview.category}</p>
                <p><strong>Entidad Destino:</strong> {selectedFilePreview.destinationEntity}</p>
                <p>
                  <strong>Ruta Almacenamiento:</strong>{' '}
                  <span className="font-mono text-xs">{selectedFilePreview.storagePathUri}</span>
                </p>
                <p>
                  <strong>Código de Control:</strong>{' '}
                  <span className="font-mono text-xs">{selectedFilePreview.sha256Checksum}</span>
                </p>
              </div>
            </div>
            <div className="flex justify-end">
              <VortexButton
                variant="primary"
                onClick={() => setSelectedFilePreview(null)}
              >
                Cerrar Visor
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
