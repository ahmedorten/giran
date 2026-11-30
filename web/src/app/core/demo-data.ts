// Fixtures captured from the running Giran API (seeded demo building).
export const DEMO: any = {
 "login": {
  "accessToken": "demo-token",
  "refreshToken": "demo",
  "expiresAt": "2026-11-30T01:00:37.9144152Z",
  "user": {
   "id": "63515a10-5dc8-4026-b366-e63b5cfe21be",
   "fullName": "محمود عبد الرحمن",
   "email": "manager@giran.app",
   "phone": null,
   "roles": [
    "Manager"
   ],
   "avatarUrl": null,
   "createdAt": "2026-11-29T23:00:29.6658705Z"
  }
 },
 "dashboard": {
  "buildingsCount": 1,
  "unitsCount": 8,
  "residentsCount": 6,
  "expectedThisMonth": 2800,
  "collectedThisMonth": 2100,
  "spentThisMonth": 7180,
  "balanceThisMonth": -5080,
  "myOutstanding": 0,
  "openRequests": 2,
  "collectionRate": 75,
  "buildings": [
   {
    "id": "ac78cb1f-1e02-4915-8cf2-ae655614f882",
    "name": "عمارة الياسمين",
    "address": "١٢ شارع الياسمين، المعادي",
    "city": "القاهرة",
    "joinCode": "YASMIN",
    "monthlyFee": 350,
    "unitsCount": 8,
    "residentsCount": 6,
    "expectedThisMonth": 2800,
    "collectedThisMonth": 2100,
    "spentThisMonth": 7180,
    "openRequests": 2,
    "isManager": true
   }
  ],
  "recentRequests": [
   {
    "id": "03bed3c3-1640-42f2-89f8-a0192f003d9c",
    "buildingId": "ac78cb1f-1e02-4915-8cf2-ae655614f882",
    "buildingName": "عمارة الياسمين",
    "unitId": "bc6157f8-30e6-46fa-a3de-3ac3b86fa7df",
    "unitNumber": "6",
    "title": "لمبة السلم في الدور الثاني",
    "description": "لمبة السلم بتقطع كل شوية، محتاجين تغييرها.",
    "category": "Electrical",
    "priority": "Normal",
    "status": "Open",
    "photoUrl": null,
    "resolutionNote": null,
    "createdByName": "سارة حسن",
    "createdAt": "2026-11-28T23:00:29.780337Z",
    "resolvedAt": null
   },
   {
    "id": "95d42d49-4dd6-44e0-8b68-2834f0e8b3f0",
    "buildingId": "ac78cb1f-1e02-4915-8cf2-ae655614f882",
    "buildingName": "عمارة الياسمين",
    "unitId": "206e3d16-e53f-4f4c-8307-bff27e06cb3a",
    "unitNumber": "3",
    "title": "تسريب مياه في سقف الحمام",
    "description": "فيه تسريب مياه ظاهر في سقف الحمام من الشقة اللي فوق، محتاج حد يبص عليه بسرعة.",
    "category": "Plumbing",
    "priority": "High",
    "status": "InProgress",
    "photoUrl": null,
    "resolutionNote": null,
    "createdByName": "سارة حسن",
    "createdAt": "2026-11-26T23:00:29.780337Z",
    "resolvedAt": null
   },
   {
    "id": "c5fc1945-71c2-436b-8e61-bc6e1caac297",
    "buildingId": "ac78cb1f-1e02-4915-8cf2-ae655614f882",
    "buildingName": "عمارة الياسمين",
    "unitId": "987a17f7-3ccc-45c9-9036-c02152a844a4",
    "unitNumber": "1",
    "title": "باب الجراج مش بيقفل",
    "description": "باب الجراج بيفضل مفتوح بعد ما العربيات تدخل.",
    "category": "Structural",
    "priority": "Urgent",
    "status": "Resolved",
    "photoUrl": null,
    "resolutionNote": "تم تغيير الكالون وضبط الباب.",
    "createdByName": "سارة حسن",
    "createdAt": "2026-11-09T23:00:29.780337Z",
    "resolvedAt": "2026-11-12T23:00:29.780337Z"
   }
  ],
  "monthlyTrend": [
   {
    "period": "2026-06",
    "collected": 0,
    "spent": 0
   },
   {
    "period": "2026-07",
    "collected": 0,
    "spent": 0
   },
   {
    "period": "2026-08",
    "collected": 0,
    "spent": 0
   },
   {
    "period": "2026-09",
    "collected": 2450,
    "spent": 0
   },
   {
    "period": "2026-10",
    "collected": 1050,
    "spent": 2150
   },
   {
    "period": "2026-11",
    "collected": 2100,
    "spent": 7180
   }
  ]
 },
 "dues": [
  {
   "id": "7e2e3b91-fec7-4ba9-90ff-0845ee2a98a9",
   "unitId": "987a17f7-3ccc-45c9-9036-c02152a844a4",
   "unitNumber": "1",
   "period": "2026-11",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-11-10T00:00:00",
   "paidAt": "2026-11-10T00:00:00",
   "note": null
  },
  {
   "id": "d1bdf49e-ae12-4ad0-a4dc-562f977770c5",
   "unitId": "2cb57779-7168-469f-8ed1-23870cb3536f",
   "unitNumber": "2",
   "period": "2026-11",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-11-10T00:00:00",
   "paidAt": "2026-11-12T00:00:00",
   "note": null
  },
  {
   "id": "4cef62f8-ad8c-47b8-9708-7e5ade846292",
   "unitId": "206e3d16-e53f-4f4c-8307-bff27e06cb3a",
   "unitNumber": "3",
   "period": "2026-11",
   "amount": 350,
   "paidAmount": 0,
   "status": "Pending",
   "dueDate": "2026-11-10T00:00:00",
   "paidAt": null,
   "note": null
  },
  {
   "id": "a2e653f4-25b2-46ba-8d23-2f028a84fa1c",
   "unitId": "7d104b24-613e-4f38-be94-070a20ae8226",
   "unitNumber": "4",
   "period": "2026-11",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-11-10T00:00:00",
   "paidAt": "2026-11-09T00:00:00",
   "note": null
  },
  {
   "id": "92d2ea27-8f5d-4437-9173-7cbb7f80f81c",
   "unitId": "245d764c-5034-409e-bd4e-66bfba12ae75",
   "unitNumber": "5",
   "period": "2026-11",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-11-10T00:00:00",
   "paidAt": "2026-11-04T00:00:00",
   "note": null
  },
  {
   "id": "210a4afb-0f6a-46c0-a856-eebf4d6c928a",
   "unitId": "bc6157f8-30e6-46fa-a3de-3ac3b86fa7df",
   "unitNumber": "6",
   "period": "2026-11",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-11-10T00:00:00",
   "paidAt": "2026-11-08T00:00:00",
   "note": null
  },
  {
   "id": "42a98943-8354-4692-97df-fca9ccf5f3b1",
   "unitId": "25b13f4b-1610-49be-ba78-ac97a6b81e43",
   "unitNumber": "7",
   "period": "2026-11",
   "amount": 350,
   "paidAmount": 0,
   "status": "Pending",
   "dueDate": "2026-11-10T00:00:00",
   "paidAt": null,
   "note": null
  },
  {
   "id": "2a71e42d-133b-4bd5-a01d-776fc1db652c",
   "unitId": "27dfea04-18ce-4454-a62d-e39388cfd0b1",
   "unitNumber": "8",
   "period": "2026-11",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-11-10T00:00:00",
   "paidAt": "2026-11-10T00:00:00",
   "note": null
  },
  {
   "id": "900f8ba7-e256-452c-a5dd-e83aeaecfd9a",
   "unitId": "987a17f7-3ccc-45c9-9036-c02152a844a4",
   "unitNumber": "1",
   "period": "2026-10",
   "amount": 350,
   "paidAmount": 0,
   "status": "Pending",
   "dueDate": "2026-10-10T00:00:00",
   "paidAt": null,
   "note": null
  },
  {
   "id": "5f265da4-6009-4635-ab99-a8ad7ebcdad7",
   "unitId": "2cb57779-7168-469f-8ed1-23870cb3536f",
   "unitNumber": "2",
   "period": "2026-10",
   "amount": 350,
   "paidAmount": 0,
   "status": "Pending",
   "dueDate": "2026-10-10T00:00:00",
   "paidAt": null,
   "note": null
  },
  {
   "id": "2a54fa2a-b040-4cd7-877d-29adc813f02b",
   "unitId": "206e3d16-e53f-4f4c-8307-bff27e06cb3a",
   "unitNumber": "3",
   "period": "2026-10",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-10-10T00:00:00",
   "paidAt": "2026-10-08T00:00:00",
   "note": null
  },
  {
   "id": "0c8206a5-857f-4592-bfdd-9a2fb4773d81",
   "unitId": "7d104b24-613e-4f38-be94-070a20ae8226",
   "unitNumber": "4",
   "period": "2026-10",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-10-10T00:00:00",
   "paidAt": "2026-10-11T00:00:00",
   "note": null
  },
  {
   "id": "d592bc19-3ca4-40c4-9e6b-6fd472ea8f18",
   "unitId": "245d764c-5034-409e-bd4e-66bfba12ae75",
   "unitNumber": "5",
   "period": "2026-10",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-10-10T00:00:00",
   "paidAt": "2026-10-04T00:00:00",
   "note": null
  },
  {
   "id": "056bf1a4-576f-4985-9413-55dcefd9473c",
   "unitId": "bc6157f8-30e6-46fa-a3de-3ac3b86fa7df",
   "unitNumber": "6",
   "period": "2026-10",
   "amount": 350,
   "paidAmount": 0,
   "status": "Pending",
   "dueDate": "2026-10-10T00:00:00",
   "paidAt": null,
   "note": null
  },
  {
   "id": "fcc3f010-1f15-42ad-a3a5-987610bb4b0b",
   "unitId": "25b13f4b-1610-49be-ba78-ac97a6b81e43",
   "unitNumber": "7",
   "period": "2026-10",
   "amount": 350,
   "paidAmount": 0,
   "status": "Pending",
   "dueDate": "2026-10-10T00:00:00",
   "paidAt": null,
   "note": null
  },
  {
   "id": "c2da22bf-20ee-4c46-9cc6-88ac5de1cc70",
   "unitId": "27dfea04-18ce-4454-a62d-e39388cfd0b1",
   "unitNumber": "8",
   "period": "2026-10",
   "amount": 350,
   "paidAmount": 0,
   "status": "Pending",
   "dueDate": "2026-10-10T00:00:00",
   "paidAt": null,
   "note": null
  },
  {
   "id": "2b4ea16a-9801-4941-95a2-1d43bf3fa5fb",
   "unitId": "987a17f7-3ccc-45c9-9036-c02152a844a4",
   "unitNumber": "1",
   "period": "2026-09",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-09-10T00:00:00",
   "paidAt": "2026-09-09T00:00:00",
   "note": null
  },
  {
   "id": "e0517f5e-b1b6-4d89-b3ba-fe7a1c1269f7",
   "unitId": "2cb57779-7168-469f-8ed1-23870cb3536f",
   "unitNumber": "2",
   "period": "2026-09",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-09-10T00:00:00",
   "paidAt": "2026-09-10T00:00:00",
   "note": null
  },
  {
   "id": "1c0e0bbf-d170-4ef6-bec6-5d2be3b56475",
   "unitId": "206e3d16-e53f-4f4c-8307-bff27e06cb3a",
   "unitNumber": "3",
   "period": "2026-09",
   "amount": 350,
   "paidAmount": 0,
   "status": "Pending",
   "dueDate": "2026-09-10T00:00:00",
   "paidAt": null,
   "note": null
  },
  {
   "id": "78576782-e440-4511-ab3b-1987e854fd21",
   "unitId": "7d104b24-613e-4f38-be94-070a20ae8226",
   "unitNumber": "4",
   "period": "2026-09",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-09-10T00:00:00",
   "paidAt": "2026-09-10T00:00:00",
   "note": null
  },
  {
   "id": "2337a59d-56b4-4856-9484-8baedf71d283",
   "unitId": "245d764c-5034-409e-bd4e-66bfba12ae75",
   "unitNumber": "5",
   "period": "2026-09",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-09-10T00:00:00",
   "paidAt": "2026-09-05T00:00:00",
   "note": null
  },
  {
   "id": "fe5109bd-fde8-4485-a3d2-d570ed22cd28",
   "unitId": "bc6157f8-30e6-46fa-a3de-3ac3b86fa7df",
   "unitNumber": "6",
   "period": "2026-09",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-09-10T00:00:00",
   "paidAt": "2026-09-06T00:00:00",
   "note": null
  },
  {
   "id": "f546a10c-9b43-46dd-9cc1-8b882e5a1dc1",
   "unitId": "25b13f4b-1610-49be-ba78-ac97a6b81e43",
   "unitNumber": "7",
   "period": "2026-09",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-09-10T00:00:00",
   "paidAt": "2026-09-02T00:00:00",
   "note": null
  },
  {
   "id": "8ca197e2-fb4a-4ba2-b7a6-81137f581e7d",
   "unitId": "27dfea04-18ce-4454-a62d-e39388cfd0b1",
   "unitNumber": "8",
   "period": "2026-09",
   "amount": 350,
   "paidAmount": 350,
   "status": "Paid",
   "dueDate": "2026-09-10T00:00:00",
   "paidAt": "2026-09-08T00:00:00",
   "note": null
  }
 ],
 "expenses": [
  {
   "id": "dbe16889-9279-4df0-b706-1d479797f0c5",
   "category": "Cleaning",
   "title": "أجر عامل النظافة",
   "description": null,
   "amount": 2500,
   "spentAt": "2026-11-21T23:00:29.780337Z",
   "vendor": "أ. رجب",
   "receiptUrl": null,
   "createdBy": "محمود عبد الرحمن"
  },
  {
   "id": "20882ef1-9c0a-44ab-8dc0-c66d1393c270",
   "category": "Security",
   "title": "أجر البواب",
   "description": null,
   "amount": 3000,
   "spentAt": "2026-11-19T23:00:29.780337Z",
   "vendor": "أ. سيد",
   "receiptUrl": null,
   "createdBy": "محمود عبد الرحمن"
  },
  {
   "id": "84cceaa9-cf3b-438c-81e4-a9a705df4f77",
   "category": "Elevator",
   "title": "صيانة الأسانسير الشهرية",
   "description": null,
   "amount": 1200,
   "spentAt": "2026-11-17T23:00:29.780337Z",
   "vendor": "شركة النيل للمصاعد",
   "receiptUrl": null,
   "createdBy": "محمود عبد الرحمن"
  },
  {
   "id": "cd46a08d-a332-4936-a9cc-9b5bc989bd5e",
   "category": "Utilities",
   "title": "فاتورة كهرباء السلم",
   "description": null,
   "amount": 480,
   "spentAt": "2026-11-14T23:00:29.780337Z",
   "vendor": "شركة الكهرباء",
   "receiptUrl": null,
   "createdBy": "محمود عبد الرحمن"
  },
  {
   "id": "46754edc-015f-40d2-81fa-fb208ac7d2bf",
   "category": "Utilities",
   "title": "فاتورة مياه",
   "description": null,
   "amount": 260,
   "spentAt": "2026-10-27T23:00:29.780337Z",
   "vendor": "شركة المياه",
   "receiptUrl": null,
   "createdBy": "محمود عبد الرحمن"
  },
  {
   "id": "91e3eab7-776d-47b2-99ec-d8cb0c1ceb7e",
   "category": "Repairs",
   "title": "إصلاح طلمبة المياه",
   "description": null,
   "amount": 950,
   "spentAt": "2026-10-25T23:00:29.780337Z",
   "vendor": "ورشة الحاج فتحي",
   "receiptUrl": null,
   "createdBy": "محمود عبد الرحمن"
  },
  {
   "id": "1372fcfa-ab55-4022-a11f-30f577b20e98",
   "category": "Cleaning",
   "title": "أدوات نظافة",
   "description": null,
   "amount": 340,
   "spentAt": "2026-10-20T23:00:29.780337Z",
   "vendor": "سوبر ماركت المدينة",
   "receiptUrl": null,
   "createdBy": "محمود عبد الرحمن"
  },
  {
   "id": "952f14d7-9b9c-40d0-b298-4a55ceeb0108",
   "category": "Landscaping",
   "title": "تنسيق الحديقة",
   "description": null,
   "amount": 600,
   "spentAt": "2026-10-05T23:00:29.780337Z",
   "vendor": "مشاتل النخيل",
   "receiptUrl": null,
   "createdBy": "محمود عبد الرحمن"
  }
 ],
 "announcements": [
  {
   "id": "e50bd738-2e75-4594-987b-0d24bf5a43a8",
   "title": "صيانة الأسانسير يوم الخميس",
   "body": "الأسانسير هيتوقف يوم الخميس من ١٠ الصبح لحد ٢ الظهر للصيانة الدورية. شكرًا لتفهمكم.",
   "isPinned": true,
   "author": "محمود عبد الرحمن",
   "publishedAt": "2026-11-27T23:00:29.780337Z"
  },
  {
   "id": "31a2aad3-5059-4d76-a19c-f26735ce6d23",
   "title": "تسوية اشتراك شهر نوفمبر",
   "body": "الاشتراك الشهري ٣٥٠ جنيه، آخر ميعاد للدفع يوم ١٠ نوفمبر. اللي دفع قبل كده مفيش عليه حاجة.",
   "isPinned": false,
   "author": "محمود عبد الرحمن",
   "publishedAt": "2026-11-20T23:00:29.780337Z"
  },
  {
   "id": "06cb698c-00fb-407a-a903-6c3cd3bf8252",
   "title": "نتيجة صيانة طلمبة المياه",
   "body": "تم تغيير طلمبة المياه وتكلفتها ٩٥٠ جنيه، الفاتورة موجودة في صفحة المصاريف.",
   "isPinned": false,
   "author": "محمود عبد الرحمن",
   "publishedAt": "2026-10-30T23:00:29.780337Z"
  }
 ],
 "statement": {
  "buildingId": "ac78cb1f-1e02-4915-8cf2-ae655614f882",
  "buildingName": "عمارة الياسمين",
  "period": "2026-11",
  "expected": 2800,
  "collected": 2100,
  "outstanding": 700,
  "spent": 7180,
  "balance": -5080,
  "paidUnits": 6,
  "totalUnits": 8,
  "collectionRate": 75,
  "expensesByCategory": [
   {
    "category": "Security",
    "total": 3000,
    "count": 1
   },
   {
    "category": "Cleaning",
    "total": 2500,
    "count": 1
   },
   {
    "category": "Elevator",
    "total": 1200,
    "count": 1
   },
   {
    "category": "Utilities",
    "total": 480,
    "count": 1
   }
  ],
  "unpaidDues": [
   {
    "id": "4cef62f8-ad8c-47b8-9708-7e5ade846292",
    "unitId": "206e3d16-e53f-4f4c-8307-bff27e06cb3a",
    "unitNumber": "3",
    "period": "2026-11",
    "amount": 350,
    "paidAmount": 0,
    "status": "Pending",
    "dueDate": "2026-11-10T00:00:00",
    "paidAt": null,
    "note": null
   },
   {
    "id": "42a98943-8354-4692-97df-fca9ccf5f3b1",
    "unitId": "25b13f4b-1610-49be-ba78-ac97a6b81e43",
    "unitNumber": "7",
    "period": "2026-11",
    "amount": 350,
    "paidAmount": 0,
    "status": "Pending",
    "dueDate": "2026-11-10T00:00:00",
    "paidAt": null,
    "note": null
   }
  ],
  "payments": [
   {
    "id": "b18d99e9-6001-48c0-9d74-be55c0a15f61",
    "dueId": "d1bdf49e-ae12-4ad0-a4dc-562f977770c5",
    "unitNumber": "2",
    "period": "2026-11",
    "amount": 350,
    "method": "BankTransfer",
    "reference": "TRX-3302",
    "paidAt": "2026-11-12T00:00:00",
    "recordedBy": "محمود عبد الرحمن",
    "note": null
   },
   {
    "id": "fc5e7d33-c81a-4b16-888e-1daf71dafce6",
    "dueId": "7e2e3b91-fec7-4ba9-90ff-0845ee2a98a9",
    "unitNumber": "1",
    "period": "2026-11",
    "amount": 350,
    "method": "VodafoneCash",
    "reference": "TRX-2114",
    "paidAt": "2026-11-10T00:00:00",
    "recordedBy": "محمود عبد الرحمن",
    "note": null
   },
   {
    "id": "3ad4624c-00c0-48ec-b815-dd808a5cab02",
    "dueId": "2a71e42d-133b-4bd5-a01d-776fc1db652c",
    "unitNumber": "8",
    "period": "2026-11",
    "amount": 350,
    "method": "Cash",
    "reference": "TRX-4829",
    "paidAt": "2026-11-10T00:00:00",
    "recordedBy": "محمود عبد الرحمن",
    "note": null
   },
   {
    "id": "c3eaaf9b-7580-49c8-872d-7127d21ed4b0",
    "dueId": "a2e653f4-25b2-46ba-8d23-2f028a84fa1c",
    "unitNumber": "4",
    "period": "2026-11",
    "amount": 350,
    "method": "VodafoneCash",
    "reference": "TRX-2355",
    "paidAt": "2026-11-09T00:00:00",
    "recordedBy": "محمود عبد الرحمن",
    "note": null
   },
   {
    "id": "26c82940-c778-43e2-bc40-2fe5c4a8364d",
    "dueId": "210a4afb-0f6a-46c0-a856-eebf4d6c928a",
    "unitNumber": "6",
    "period": "2026-11",
    "amount": 350,
    "method": "VodafoneCash",
    "reference": "TRX-8902",
    "paidAt": "2026-11-08T00:00:00",
    "recordedBy": "محمود عبد الرحمن",
    "note": null
   },
   {
    "id": "e13d5262-d1e0-4a6a-9c8b-fdbeb7de583b",
    "dueId": "92d2ea27-8f5d-4437-9173-7cbb7f80f81c",
    "unitNumber": "5",
    "period": "2026-11",
    "amount": 350,
    "method": "Cash",
    "reference": "TRX-2330",
    "paidAt": "2026-11-04T00:00:00",
    "recordedBy": "محمود عبد الرحمن",
    "note": null
   }
  ],
  "expenses": [
   {
    "id": "dbe16889-9279-4df0-b706-1d479797f0c5",
    "category": "Cleaning",
    "title": "أجر عامل النظافة",
    "description": null,
    "amount": 2500,
    "spentAt": "2026-11-21T23:00:29.780337Z",
    "vendor": "أ. رجب",
    "receiptUrl": null,
    "createdBy": ""
   },
   {
    "id": "20882ef1-9c0a-44ab-8dc0-c66d1393c270",
    "category": "Security",
    "title": "أجر البواب",
    "description": null,
    "amount": 3000,
    "spentAt": "2026-11-19T23:00:29.780337Z",
    "vendor": "أ. سيد",
    "receiptUrl": null,
    "createdBy": ""
   },
   {
    "id": "84cceaa9-cf3b-438c-81e4-a9a705df4f77",
    "category": "Elevator",
    "title": "صيانة الأسانسير الشهرية",
    "description": null,
    "amount": 1200,
    "spentAt": "2026-11-17T23:00:29.780337Z",
    "vendor": "شركة النيل للمصاعد",
    "receiptUrl": null,
    "createdBy": ""
   },
   {
    "id": "cd46a08d-a332-4936-a9cc-9b5bc989bd5e",
    "category": "Utilities",
    "title": "فاتورة كهرباء السلم",
    "description": null,
    "amount": 480,
    "spentAt": "2026-11-14T23:00:29.780337Z",
    "vendor": "شركة الكهرباء",
    "receiptUrl": null,
    "createdBy": ""
   }
  ]
 },
 "maintenance": [
  {
   "id": "03bed3c3-1640-42f2-89f8-a0192f003d9c",
   "buildingId": "ac78cb1f-1e02-4915-8cf2-ae655614f882",
   "buildingName": "عمارة الياسمين",
   "unitId": "bc6157f8-30e6-46fa-a3de-3ac3b86fa7df",
   "unitNumber": "6",
   "title": "لمبة السلم في الدور الثاني",
   "description": "لمبة السلم بتقطع كل شوية، محتاجين تغييرها.",
   "category": "Electrical",
   "priority": "Normal",
   "status": "Open",
   "photoUrl": null,
   "resolutionNote": null,
   "createdByName": "سارة حسن",
   "createdAt": "2026-11-28T23:00:29.780337Z",
   "resolvedAt": null
  },
  {
   "id": "95d42d49-4dd6-44e0-8b68-2834f0e8b3f0",
   "buildingId": "ac78cb1f-1e02-4915-8cf2-ae655614f882",
   "buildingName": "عمارة الياسمين",
   "unitId": "206e3d16-e53f-4f4c-8307-bff27e06cb3a",
   "unitNumber": "3",
   "title": "تسريب مياه في سقف الحمام",
   "description": "فيه تسريب مياه ظاهر في سقف الحمام من الشقة اللي فوق، محتاج حد يبص عليه بسرعة.",
   "category": "Plumbing",
   "priority": "High",
   "status": "InProgress",
   "photoUrl": null,
   "resolutionNote": null,
   "createdByName": "سارة حسن",
   "createdAt": "2026-11-26T23:00:29.780337Z",
   "resolvedAt": null
  },
  {
   "id": "c5fc1945-71c2-436b-8e61-bc6e1caac297",
   "buildingId": "ac78cb1f-1e02-4915-8cf2-ae655614f882",
   "buildingName": "عمارة الياسمين",
   "unitId": "987a17f7-3ccc-45c9-9036-c02152a844a4",
   "unitNumber": "1",
   "title": "باب الجراج مش بيقفل",
   "description": "باب الجراج بيفضل مفتوح بعد ما العربيات تدخل.",
   "category": "Structural",
   "priority": "Urgent",
   "status": "Resolved",
   "photoUrl": null,
   "resolutionNote": "تم تغيير الكالون وضبط الباب.",
   "createdByName": "سارة حسن",
   "createdAt": "2026-11-09T23:00:29.780337Z",
   "resolvedAt": "2026-11-12T23:00:29.780337Z"
  }
 ],
 "units": [
  {
   "id": "d09f8779-5b46-4dfd-81c8-ecb016e9d5b6",
   "number": "1",
   "floor": 0,
   "rooms": 2,
   "monthlyFee": 350,
   "notes": null,
   "residentsCount": 1
  },
  {
   "id": "32d63bba-01e5-4fad-a994-ec824e482f36",
   "number": "2",
   "floor": 0,
   "rooms": 3,
   "monthlyFee": 350,
   "notes": null,
   "residentsCount": 1
  },
  {
   "id": "cc9cf34a-45a4-4182-b5b0-7d55129ea3cb",
   "number": "3",
   "floor": 1,
   "rooms": 3,
   "monthlyFee": 350,
   "notes": null,
   "residentsCount": 1
  },
  {
   "id": "328dbe2d-1e67-479e-9398-99a68d42f983",
   "number": "4",
   "floor": 1,
   "rooms": 2,
   "monthlyFee": 350,
   "notes": null,
   "residentsCount": 1
  },
  {
   "id": "eb7ec983-5245-4da0-8009-71635d86ff81",
   "number": "5",
   "floor": 2,
   "rooms": 3,
   "monthlyFee": 350,
   "notes": null,
   "residentsCount": 1
  },
  {
   "id": "5f83ed78-e6fe-4ada-92d1-deb142c3f99e",
   "number": "6",
   "floor": 2,
   "rooms": 3,
   "monthlyFee": 350,
   "notes": null,
   "residentsCount": 1
  },
  {
   "id": "226de458-6c3b-4e54-a900-3431756263b4",
   "number": "7",
   "floor": 3,
   "rooms": 2,
   "monthlyFee": 350,
   "notes": null,
   "residentsCount": 0
  },
  {
   "id": "31419356-2c15-4efc-8605-cf7ba9846938",
   "number": "8",
   "floor": 3,
   "rooms": 3,
   "monthlyFee": 350,
   "notes": null,
   "residentsCount": 0
  }
 ],
 "residents": [
  {
   "id": "829c42aa-83e0-43c8-b0b9-6b934576c1c0",
   "fullName": "سارة حسن",
   "email": "resident@giran.app",
   "phone": "01001234567",
   "unitId": "d09f8779-5b46-4dfd-81c8-ecb016e9d5b6",
   "unitNumber": "1",
   "isOwner": true,
   "isActive": true,
   "hasAccount": true,
   "joinedAt": "2026-06-30T18:22:19.2295418Z"
  },
  {
   "id": "980bda5f-5529-4a69-b19e-6d46c50acc3d",
   "fullName": "مصطفى كامل",
   "email": "mostafa@example.com",
   "phone": "01007654321",
   "unitId": "32d63bba-01e5-4fad-a994-ec824e482f36",
   "unitNumber": "2",
   "isOwner": true,
   "isActive": true,
   "hasAccount": false,
   "joinedAt": "2026-06-30T18:22:19.2295418Z"
  },
  {
   "id": "cfaa12bc-2ef7-4789-94de-e5d9219c4cc9",
   "fullName": "هند فؤاد",
   "email": "hend@example.com",
   "phone": "01112345678",
   "unitId": "cc9cf34a-45a4-4182-b5b0-7d55129ea3cb",
   "unitNumber": "3",
   "isOwner": false,
   "isActive": true,
   "hasAccount": false,
   "joinedAt": "2026-06-30T18:22:19.2295418Z"
  },
  {
   "id": "fd59bcd7-c0da-482c-80d4-2fc7d57099fb",
   "fullName": "كريم الشاذلي",
   "email": "karim@example.com",
   "phone": "01223456789",
   "unitId": "328dbe2d-1e67-479e-9398-99a68d42f983",
   "unitNumber": "4",
   "isOwner": true,
   "isActive": true,
   "hasAccount": false,
   "joinedAt": "2026-06-30T18:22:19.2295418Z"
  },
  {
   "id": "dd5b9dc8-10b2-4173-a38d-4274154600de",
   "fullName": "نهى سامي",
   "email": "noha@example.com",
   "phone": "01098765432",
   "unitId": "eb7ec983-5245-4da0-8009-71635d86ff81",
   "unitNumber": "5",
   "isOwner": false,
   "isActive": true,
   "hasAccount": false,
   "joinedAt": "2026-06-30T18:22:19.2295418Z"
  },
  {
   "id": "799bd8cf-a53c-4686-a01c-07855381ab7d",
   "fullName": "عمرو زكي",
   "email": "amr@example.com",
   "phone": "01134567890",
   "unitId": "5f83ed78-e6fe-4ada-92d1-deb142c3f99e",
   "unitNumber": "6",
   "isOwner": true,
   "isActive": true,
   "hasAccount": false,
   "joinedAt": "2026-06-30T18:22:19.2295418Z"
  }
 ]
};
