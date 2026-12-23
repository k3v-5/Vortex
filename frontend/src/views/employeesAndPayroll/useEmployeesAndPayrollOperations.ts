import { api } from '../../api/client';
import {
  AddEmployeeIncidentPayload,
  CreateEmployeePayload,
} from '../../types/modular-engine';
import {
  EmployeeCreateFormData,
  EmployeeIncidentFormData,
  PayrollSimFormData,
} from './employeesAndPayrollTypes';
import { useEmployeesAndPayrollData } from './useEmployeesAndPayrollData';

export function useEmployeesAndPayrollOperations(
  data: ReturnType<typeof useEmployeesAndPayrollData>
) {
  const {
    selectedCompanyId,
    setErrorMsg,
    setSuccessMsg,
    setSelectedEmployee,
    setShowDetailModal,
    setShowIncidentModal,
    setIncidentTargetEmployeeId,
    setIncidentTargetEmployeeName,
    setEligibilityResult,
    setShowEligibilityModal,
    setShowCreateModal,
    setCalcResult,
    setCalculating,
    loadEmployees,
    selectedEmployee,
    incidentTargetEmployeeId,
  } = data;

  const handleViewDetails = async (id: number) => {
    setErrorMsg(null);
    try {
      const details = await api.getEmployeeById(id);
      setSelectedEmployee(details);
      setShowDetailModal(true);
    } catch (err: any) {
      setErrorMsg(err.message || 'Failed to retrieve employee record');
    }
  };

  const handleOpenIncidentModal = (id: number, name: string) => {
    setIncidentTargetEmployeeId(id);
    setIncidentTargetEmployeeName(name);
    setShowIncidentModal(true);
  };

  const handleSaveIncident = async (formData: EmployeeIncidentFormData) => {
    if (!incidentTargetEmployeeId) return;
    setErrorMsg(null);
    try {
      const payload: AddEmployeeIncidentPayload = {
        incidentType: formData.type,
        startDate: new Date(formData.startDate).toISOString(),
        endDate: new Date(formData.endDate).toISOString(),
        daysCount: Number(formData.days),
        comments: formData.comments,
        deductionOrBonusAmount: Number(formData.amount),
        isApproved: true,
      };
      await api.addEmployeeIncident(incidentTargetEmployeeId, payload);
      setSuccessMsg('Operational incident recorded and applied successfully.');
      setShowIncidentModal(false);
      if (selectedEmployee && selectedEmployee.id === incidentTargetEmployeeId) {
        handleViewDetails(incidentTargetEmployeeId);
      }
      loadEmployees();
    } catch (err: any) {
      setErrorMsg(err.message || 'Failed to register operational incident');
    }
  };

  const handleCheckEligibility = async (id: number) => {
    setErrorMsg(null);
    try {
      const res = await api.validateDriverEligibility(id);
      setEligibilityResult(res);
      setShowEligibilityModal(true);
    } catch (err: any) {
      setErrorMsg(err.message || 'Failed to validate dispatch aptitude');
    }
  };

  const handleCalculatePayroll = async (formData: PayrollSimFormData) => {
    if (!formData.employeeId) return;
    setCalculating(true);
    setErrorMsg(null);
    try {
      const res = await api.calculateDriverPayroll({
        employeeId: formData.employeeId,
        kilometersTraveled: Number(formData.kilometers),
        isDoubleArticulated: formData.isDoubleArticulated,
        unjustifiedAbsences: Number(formData.absences),
      });
      setCalcResult(res);
    } catch (err: any) {
      setErrorMsg(err.message || 'Failed to calculate mileage settlement');
    } finally {
      setCalculating(false);
    }
  };

  const handleCreateEmployee = async (formData: EmployeeCreateFormData) => {
    setErrorMsg(null);
    try {
      const payload: CreateEmployeePayload = {
        companyId: selectedCompanyId,
        employeeNumber: formData.employeeNumber,
        firstName: formData.firstName.trim(),
        lastName: formData.lastName.trim(),
        secondLastName: formData.secondLastName.trim() || undefined,
        rfc: formData.rfc.trim().toUpperCase(),
        curp: formData.curp.trim().toUpperCase(),
        jobTitle: formData.jobTitle.trim(),
        email:
          formData.email.trim() ||
          `${formData.employeeNumber.toLowerCase()}@vortex.internal`,
        phone: formData.phone.trim(),
        department: formData.department,
        dailySalary: Number(formData.dailySalary),
        weeklySalary: Number(formData.weeklySalary),
        payPerKilometerRate: Number(formData.payPerKm),
        nss: formData.nss.trim(),
        imssSalary: Number(formData.imssSalary),
        fiscalPostalCode: formData.fiscalPostalCode.trim(),
        isDriver: formData.isDriver,
        licenseNumber: formData.isDriver ? formData.licenseNumber.trim() : undefined,
        licenseType: formData.isDriver ? formData.licenseType : undefined,
        licenseExpiryDate:
          formData.isDriver && formData.licenseExpiry
            ? new Date(formData.licenseExpiry).toISOString()
            : undefined,
        medicalCertificateExpiry:
          formData.isDriver && formData.medicalExpiry
            ? new Date(formData.medicalExpiry).toISOString()
            : undefined,
        doubleArticulatedCertified: formData.isDriver
          ? formData.doubleArticulated
          : false,
        yearsOfExperience: formData.isDriver ? Number(formData.experienceYears) : 0,
      };

      await api.createEmployee(payload);
      setSuccessMsg(`Employee ${formData.employeeNumber} successfully registered.`);
      setShowCreateModal(false);
      loadEmployees();
    } catch (err: any) {
      setErrorMsg(err.message || 'Failed to create employee record');
    }
  };

  return {
    handleViewDetails,
    handleOpenIncidentModal,
    handleSaveIncident,
    handleCheckEligibility,
    handleCalculatePayroll,
    handleCreateEmployee,
  };
}
