"use client";

import { useState, type FormEvent } from "react";

const steps = ["اطلاعات مجموعه", "حساب مدیر", "خروجی فیش"];
const initialForm = {
  cafeName: "",
  cafeSubtitle: "",
  address: "",
  phone: "",
  socialMedia: "",
  footerMessage: "از خرید شما متشکریم",
  adminName: "",
  password: "",
  printMode: "PREVIEW",
};

const receiptFields = [
  { key: "cafeName", label: "نام مجموعه", maxLength: 100 },
  { key: "cafeSubtitle", label: "نام شعبه", maxLength: 100 },
  { key: "phone", label: "شماره تماس", maxLength: 40 },
  { key: "address", label: "نشانی", maxLength: 250 },
  { key: "socialMedia", label: "شبکه اجتماعی", maxLength: 100 },
  { key: "footerMessage", label: "متن پایین فیش", maxLength: 140 },
] as const;

export default function FirstRun({ apiBase, onComplete }: { apiBase: string; onComplete: () => void }) {
  const [step, setStep] = useState(0);
  const [form, setForm] = useState(initialForm);
  const [confirmation, setConfirmation] = useState("");
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);

  async function advance(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (saving) return;
    setError("");
    if (step === 0 && !form.cafeName.trim()) {
      setError("نام مجموعه را وارد کنید.");
      return;
    }
    if (step === 1 && (!form.adminName.trim() || form.password.trim().length < 8 || form.password !== confirmation)) {
      setError("نام مدیر را وارد کنید و رمز حداقل ۸ کاراکتری را یکسان بنویسید.");
      return;
    }
    if (step < 2) {
      setStep(step + 1);
      return;
    }

    setSaving(true);
    try {
      const response = await fetch(`${apiBase}/api/setup`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(form),
      });
      if (response.status === 409 || response.ok) {
        onComplete();
        return;
      }
      const data = await response.json().catch(() => null);
      setError(typeof data?.detail === "string" ? data.detail : "ذخیره انجام نشد. اطلاعات را بررسی کنید.");
    } catch {
      setError("ارتباط با سرویس کافه وان قطع شد. دوباره تلاش کنید.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="cafe-login-main cafe-first-run">
      <h1>راه‌اندازی کافه وان</h1>
      <ol className="cafe-setup-steps" aria-label="مراحل راه‌اندازی">
        {steps.map((label, index) => (
          <li key={label} aria-current={step === index ? "step" : undefined}>{label}</li>
        ))}
      </ol>
      <form key={step} onSubmit={advance} className="space-y-4">
        {step === 0 && (
          <fieldset>
            <legend className="mb-2 text-sm font-bold">مشخصات چاپ‌شده روی فیش</legend>
            <div className="grid gap-3 sm:grid-cols-2">
              {receiptFields.map(({ key, label, maxLength }) => (
                <label className="cafe-setup-field" key={key}>
                  <span>{label}{key === "cafeName" && " (الزامی)"}</span>
                  <input
                    required={key === "cafeName"}
                    autoFocus={key === "cafeName"}
                    maxLength={maxLength}
                    inputMode={key === "phone" ? "tel" : undefined}
                    value={form[key]}
                    onChange={event => setForm({ ...form, [key]: event.target.value })}
                  />
                </label>
              ))}
            </div>
          </fieldset>
        )}
        {step === 1 && (
          <fieldset className="space-y-3">
            <legend className="mb-2 text-sm font-bold">حساب مدیر مجموعه</legend>
            <label className="cafe-setup-field">
              <span>نام مدیر</span>
              <input required autoFocus maxLength={100} value={form.adminName} onChange={event => setForm({ ...form, adminName: event.target.value })} />
            </label>
            <label className="cafe-setup-field">
              <span>رمز مدیریت (حداقل ۸ کاراکتر)</span>
              <input required type="password" autoComplete="new-password" dir="ltr" minLength={8} maxLength={128} value={form.password} onChange={event => setForm({ ...form, password: event.target.value })} />
            </label>
            <label className="cafe-setup-field">
              <span>تکرار رمز مدیریت</span>
              <input required type="password" autoComplete="new-password" dir="ltr" value={confirmation} onChange={event => setConfirmation(event.target.value)} />
            </label>
          </fieldset>
        )}
        {step === 2 && (
          <fieldset className="space-y-3" disabled={saving}>
            <legend className="mb-2 text-sm font-bold">خروجی فیش برای {form.cafeName.trim()}</legend>
            <label className="cafe-setup-field">
              <span>بعد از ثبت فروش چه اتفاقی بیفتد؟</span>
              <select autoFocus value={form.printMode} onChange={event => setForm({ ...form, printMode: event.target.value })}>
                <option value="PREVIEW">نمایش پیش‌نمایش فیش</option>
                <option value="PRINTER">ارسال به چاپگر پیش‌فرض ویندوز</option>
                <option value="BOTH">پیش‌نمایش و ارسال به چاپگر</option>
                <option value="NONE">بدون چاپ خودکار</option>
              </select>
            </label>
            <p className="text-xs leading-6 text-[#6b6057]">بعد از ورود، تست چاپ و انتخاب چاپگر اختصاصی در تنظیمات سیستم در دسترس است.</p>
          </fieldset>
        )}
        {error && <p role="alert" className="rounded-lg border border-rose-200 bg-rose-50 p-3 text-sm text-rose-800">{error}</p>}
        <div className="flex gap-2">
          {step > 0 && (
            <button type="button" className="cafe-setup-back px-4" disabled={saving} onClick={() => { setError(""); setStep(step - 1); }}>
              بازگشت
            </button>
          )}
          <button type="submit" className="cafe-login-submit" disabled={saving}>
            {saving ? "در حال ذخیره…" : step === 2 ? "پایان راه‌اندازی" : "ادامه"}
          </button>
        </div>
      </form>
    </div>
  );
}
