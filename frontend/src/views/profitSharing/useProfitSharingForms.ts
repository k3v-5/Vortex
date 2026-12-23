import { useState } from 'react';
import type {
  ProfitSharingReceiptDto,
  CalculatePtuPreviewResult,
} from '../../types/modular-engine';

export const useProfitSharingForms = () => {
  const [isDetailModalOpen, setIsDetailModalOpen] = useState<boolean>(false);
  const [selectedReceipt, setSelectedReceipt] = useState<ProfitSharingReceiptDto | null>(null);

  const [isNewReceiptModalOpen, setIsNewReceiptModalOpen] = useState<boolean>(false);
  const [isMarbeteModalOpen, setIsMarbeteModalOpen] = useState<boolean>(false);
  const [isDisperseModalOpen, setIsDisperseModalOpen] = useState<boolean>(false);

  // Simulation form
  const [simEmployeeId, setSimEmployeeId] = useState<number>(0);
  const [umaValue, setUmaValue] = useState<number>(0);
  const [simDailyWage, setSimDailyWage] = useState<number>(0);
  const [simDaysWorked, setSimDaysWorked] = useState<number>(0);
  const [simSalariesEarned, setSimSalariesEarned] = useState<number>(0);
  const [simAvgPtu3Y, setSimAvgPtu3Y] = useState<number>(0);
  const [simPoolTotal, setSimPoolTotal] = useState<number>(0);
  const [simTotalDays, setSimTotalDays] = useState<number>(0);
  const [simTotalSalaries, setSimTotalSalaries] = useState<number>(0);
  const [simResult, setSimResult] = useState<CalculatePtuPreviewResult | null>(null);

  // New receipt form
  const [newEmpId, setNewEmpId] = useState<number>(0);
  const [newEmpNumber, setNewEmpNumber] = useState<string>('');
  const [newEmpName, setNewEmpName] = useState<string>('');
  const [newEmpDept, setNewEmpDept] = useState<string>('');
  const [newEmpPos, setNewEmpPos] = useState<string>('');
  const [newHireDate, setNewHireDate] = useState<string>('');
  const [newDailyWage, setNewDailyWage] = useState<number>(0);
  const [newDaysWorked, setNewDaysWorked] = useState<number>(0);
  const [newSalariesEarned, setNewSalariesEarned] = useState<number>(0);
  const [newAvg3Y, setNewAvg3Y] = useState<number>(0);

  // Marbete form
  const [marbeteEmpId, setMarbeteEmpId] = useState<number>(0);
  const [marbeteEmpNum, setMarbeteEmpNum] = useState<string>('');
  const [marbeteEmpName, setMarbeteEmpName] = useState<string>('');
  const [marbeteAmount, setMarbeteAmount] = useState<number>(0);
  const [marbeteMethod, setMarbeteMethod] = useState<string>('TRANSFER_SPEI');
  const [marbeteBatch, setMarbeteBatch] = useState<string>('');
  const [marbeteBox, setMarbeteBox] = useState<string>('');
  const [marbeteWitness, setMarbeteWitness] = useState<string>('');
  const [marbeteNotes, setMarbeteNotes] = useState<string>('');

  // Disperse form
  const [disperseBank, setDisperseBank] = useState<string>('BBVA');
  const [disperseResultToken, setDisperseResultToken] = useState<string | null>(null);

  // Adjustment concept form
  const [adjConceptCode, setAdjConceptCode] = useState<string>('');
  const [adjConceptDesc, setAdjConceptDesc] = useState<string>('');
  const [adjType, setAdjType] = useState<string>('DEDUCTION');
  const [adjAmount, setAdjAmount] = useState<number>(0);
  const [adjReason, setAdjReason] = useState<string>('');

  const resetAdjustmentForm = () => {
    setAdjConceptCode('');
    setAdjConceptDesc('');
    setAdjType('DEDUCTION');
    setAdjAmount(0);
    setAdjReason('');
  };

  return {
    isDetailModalOpen,
    setIsDetailModalOpen,
    selectedReceipt,
    setSelectedReceipt,
    isNewReceiptModalOpen,
    setIsNewReceiptModalOpen,
    isMarbeteModalOpen,
    setIsMarbeteModalOpen,
    isDisperseModalOpen,
    setIsDisperseModalOpen,

    simEmployeeId,
    setSimEmployeeId,
    umaValue,
    setUmaValue,
    simDailyWage,
    setSimDailyWage,
    simDaysWorked,
    setSimDaysWorked,
    simSalariesEarned,
    setSimSalariesEarned,
    simAvgPtu3Y,
    setSimAvgPtu3Y,
    simPoolTotal,
    setSimPoolTotal,
    simTotalDays,
    setSimTotalDays,
    simTotalSalaries,
    setSimTotalSalaries,
    simResult,
    setSimResult,

    newEmpId,
    setNewEmpId,
    newEmpNumber,
    setNewEmpNumber,
    newEmpName,
    setNewEmpName,
    newEmpDept,
    setNewEmpDept,
    newEmpPos,
    setNewEmpPos,
    newHireDate,
    setNewHireDate,
    newDailyWage,
    setNewDailyWage,
    newDaysWorked,
    setNewDaysWorked,
    newSalariesEarned,
    setNewSalariesEarned,
    newAvg3Y,
    setNewAvg3Y,

    marbeteEmpId,
    setMarbeteEmpId,
    marbeteEmpNum,
    setMarbeteEmpNum,
    marbeteEmpName,
    setMarbeteEmpName,
    marbeteAmount,
    setMarbeteAmount,
    marbeteMethod,
    setMarbeteMethod,
    marbeteBatch,
    setMarbeteBatch,
    marbeteBox,
    setMarbeteBox,
    marbeteWitness,
    setMarbeteWitness,
    marbeteNotes,
    setMarbeteNotes,

    disperseBank,
    setDisperseBank,
    disperseResultToken,
    setDisperseResultToken,

    adjConceptCode,
    setAdjConceptCode,
    adjConceptDesc,
    setAdjConceptDesc,
    adjType,
    setAdjType,
    adjAmount,
    setAdjAmount,
    adjReason,
    setAdjReason,
    resetAdjustmentForm,
  };
};

export type ProfitSharingForms = ReturnType<typeof useProfitSharingForms>;
