import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { useVortexTheme } from '../../components/vortex';
import {
  CreateCorporateShareholderRequest,
  CreateCorporateCompanyGroupRequest,
  SaveCompanyParameterSettingRequest,
  CreateOperatingBaseRequest,
} from '../../types/modular-engine';

export interface CorporateGovernanceModalsPart1Props {
  isShareholderModalOpen: boolean;
  setIsShareholderModalOpen: (v: boolean) => void;
  newShareholder: CreateCorporateShareholderRequest;
  setNewShareholder: React.Dispatch<React.SetStateAction<CreateCorporateShareholderRequest>>;
  handleCreateShareholder: (e: React.FormEvent) => Promise<void>;

  isGroupModalOpen: boolean;
  setIsGroupModalOpen: (v: boolean) => void;
  newGroup: CreateCorporateCompanyGroupRequest;
  setNewGroup: React.Dispatch<React.SetStateAction<CreateCorporateCompanyGroupRequest>>;
  handleCreateGroup: (e: React.FormEvent) => Promise<void>;

  isParamModalOpen: boolean;
  setIsParamModalOpen: (v: boolean) => void;
  newParam: SaveCompanyParameterSettingRequest;
  setNewParam: React.Dispatch<React.SetStateAction<SaveCompanyParameterSettingRequest>>;
  handleSaveParam: (e: React.FormEvent) => Promise<void>;

  isBaseModalOpen: boolean;
  setIsBaseModalOpen: (v: boolean) => void;
  newBase: CreateOperatingBaseRequest;
  setNewBase: React.Dispatch<React.SetStateAction<CreateOperatingBaseRequest>>;
  handleCreateBase: (e: React.FormEvent) => Promise<void>;
}

export const CorporateGovernanceModalsPart1: React.FC<CorporateGovernanceModalsPart1Props> = ({
  isShareholderModalOpen,
  setIsShareholderModalOpen,
  newShareholder,
  setNewShareholder,
  handleCreateShareholder,
  isGroupModalOpen,
  setIsGroupModalOpen,
  newGroup,
  setNewGroup,
  handleCreateGroup,
  isParamModalOpen,
  setIsParamModalOpen,
  newParam,
  setNewParam,
  handleSaveParam,
  isBaseModalOpen,
  setIsBaseModalOpen,
  newBase,
  setNewBase,
  handleCreateBase,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {/* Modal: Accionista */}
      <VortexModal
        isOpen={isShareholderModalOpen}
        onClose={() => setIsShareholderModalOpen(false)}
        title="Registrar Nuevo Accionista"
      >
        <form onSubmit={handleCreateShareholder} className="space-y-4">
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Nombre o Razón Social
            </label>
            <VortexInput
              value={newShareholder.fullName}
              onChange={(val) => setNewShareholder({ ...newShareholder, fullName: val })}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('RFC')}
              </label>
              <VortexInput
                value={newShareholder.rfc}
                onChange={(val) => setNewShareholder({ ...newShareholder, rfc: val })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Código Postal')}
              </label>
              <VortexInput
                value={newShareholder.postalCode}
                onChange={(val) => setNewShareholder({ ...newShareholder, postalCode: val })}
                required
              />
            </div>
          </div>
          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                % Accionario
              </label>
              <VortexInput
                type="number"
                step="0.01"
                value={newShareholder.shareholdingPercentage}
                onChange={(val) => setNewShareholder({ ...newShareholder, shareholdingPercentage: parseFloat(val) || 0 })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                No. Acciones
              </label>
              <VortexInput
                type="number"
                value={newShareholder.sharesCount}
                onChange={(val) => setNewShareholder({ ...newShareholder, sharesCount: parseInt(val) || 0 })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Cargo Consejo
              </label>
              <VortexSelect
                value={newShareholder.boardRole}
                onChange={(val) => setNewShareholder({ ...newShareholder, boardRole: val })}
                options={[
                  { value: 'PRESIDENTE', label: 'Presidente' },
                  { value: 'SECRETARIO', label: 'Secretario' },
                  { value: 'TESORERO', label: 'Tesorero' },
                  { value: 'VOCAL', label: 'Vocal' },
                  { value: 'ACCIONISTA', label: 'Accionista' },
                ]}
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsShareholderModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Accionista
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Grupo Corporativo */}
      <VortexModal
        isOpen={isGroupModalOpen}
        onClose={() => setIsGroupModalOpen(false)}
        title={t('Crear Grupo Corporativo o Consorcio')}
      >
        <form onSubmit={handleCreateGroup} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Código de Grupo
              </label>
              <VortexInput
                value={newGroup.groupCode}
                onChange={(val) => setNewGroup({ ...newGroup, groupCode: val })}
                placeholder="GRP-LOGISTICA"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Tipo de Agrupación
              </label>
              <VortexSelect
                value={newGroup.groupType}
                onChange={(val) => setNewGroup({ ...newGroup, groupType: val })}
                options={[
                  { value: 'HOLDING', label: 'Holding' },
                  { value: 'CONSORCIO', label: 'Consorcio' },
                  { value: 'FILIAL', label: 'Filial' },
                  { value: 'ALIANZA', label: 'Alianza Estratégica' },
                ]}
              />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Nombre del Grupo
            </label>
            <VortexInput
              value={newGroup.groupName}
              onChange={(val) => setNewGroup({ ...newGroup, groupName: val })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Descripción')}
            </label>
            <VortexTextarea
              value={newGroup.description}
              onChange={(val) => setNewGroup({ ...newGroup, description: val })}
              rows={2}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsGroupModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Grupo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Parámetro Empresa */}
      <VortexModal
        isOpen={isParamModalOpen}
        onClose={() => setIsParamModalOpen(false)}
        title={t('Configurar Parámetro Institucional')}
      >
        <form onSubmit={handleSaveParam} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Clave')}
              </label>
              <VortexInput
                value={newParam.parameterKey}
                onChange={(val) => setNewParam({ ...newParam, parameterKey: val })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Categoría')}
              </label>
              <VortexSelect
                value={newParam.category}
                onChange={(val) => setNewParam({ ...newParam, category: val })}
                options={[
                  { value: 'FACTURACION', label: 'Facturación' },
                  { value: 'CONTABILIDAD', label: 'Contabilidad' },
                  { value: 'OPERACIONES', label: 'Operaciones' },
                  { value: 'SEGURIDAD', label: 'Seguridad' },
                  { value: 'RH', label: 'Recursos Humanos' },
                ]}
              />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Nombre Descriptivo')}
            </label>
            <VortexInput
              value={newParam.parameterName}
              onChange={(val) => setNewParam({ ...newParam, parameterName: val })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Valor Configurado
            </label>
            <VortexInput
              value={newParam.parameterValue}
              onChange={(val) => setNewParam({ ...newParam, parameterValue: val })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Descripción')}
            </label>
            <VortexTextarea
              value={newParam.description}
              onChange={(val) => setNewParam({ ...newParam, description: val })}
              rows={2}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsParamModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Parámetro
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Base Operativa */}
      <VortexModal
        isOpen={isBaseModalOpen}
        onClose={() => setIsBaseModalOpen(false)}
        title="Registrar Terminal o Base Operativa"
      >
        <form onSubmit={handleCreateBase} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Código Base
              </label>
              <VortexInput
                value={newBase.code}
                onChange={(val) => setNewBase({ ...newBase, code: val })}
                placeholder="BASE-SLP"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Prefijo Contable
              </label>
              <VortexInput
                value={newBase.accountingPrefix}
                onChange={(val) => setNewBase({ ...newBase, accountingPrefix: val })}
                placeholder="05-SLP"
                required
              />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Nombre Terminal
            </label>
            <VortexInput
              value={newBase.name}
              onChange={(val) => setNewBase({ ...newBase, name: val })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Dirección Completa
            </label>
            <VortexInput
              value={newBase.address}
              onChange={(val) => setNewBase({ ...newBase, address: val })}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Ciudad')}
              </label>
              <VortexInput
                value={newBase.locationCity}
                onChange={(val) => setNewBase({ ...newBase, locationCity: val })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Estado')}
              </label>
              <VortexInput
                value={newBase.state}
                onChange={(val) => setNewBase({ ...newBase, state: val })}
                required
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsBaseModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Base
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
