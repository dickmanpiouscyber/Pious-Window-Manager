#include <windows.h>
#include <stdarg.h>

#ifndef WDA_NONE
#define WDA_NONE 0x00000000
#endif
#ifndef WDA_MONITOR
#define WDA_MONITOR 0x00000001
#endif
#ifndef WDA_EXCLUDEFROMCAPTURE
#define WDA_EXCLUDEFROMCAPTURE 0x00000011
#endif

static wchar_t g_logPath[MAX_PATH] = { 0 };
static DWORD   g_lastFailLog = 0;

static void InitLogPath(HMODULE hMod) {
    wchar_t dllPath[MAX_PATH];
    DWORD n = GetModuleFileNameW(hMod, dllPath, MAX_PATH);
    if (n == 0) return;
    wchar_t* slash = wcsrchr(dllPath, L'\\');
    if (slash) *(slash + 1) = 0;
    lstrcpyW(g_logPath, dllPath);
    lstrcatW(g_logPath, L"pioushider_dll.log");
}

static void LogDll(const char* fmt, ...) {
    if (!g_logPath[0]) return;
    HANDLE h = CreateFileW(g_logPath, FILE_APPEND_DATA,
        FILE_SHARE_READ | FILE_SHARE_WRITE, nullptr, OPEN_ALWAYS,
        FILE_ATTRIBUTE_NORMAL, nullptr);
    if (h == INVALID_HANDLE_VALUE) return;

    char buf[1024];
    SYSTEMTIME st;
    GetLocalTime(&st);

    int n = wsprintfA(buf, "%02d:%02d:%02d.%03d [pid %lu] ",
        st.wHour, st.wMinute, st.wSecond, st.wMilliseconds,
        (unsigned long)GetCurrentProcessId());

    va_list ap;
    va_start(ap, fmt);
    wvsprintfA(buf + n, fmt, ap);
    va_end(ap);

    int len = lstrlenA(buf);
    buf[len++] = '\r';
    buf[len++] = '\n';

    DWORD written = 0;
    WriteFile(h, buf, len, &written, nullptr);
    CloseHandle(h);
}

static BOOL SetAffinitySmart(HWND hwnd, BOOL exclude) {
    if (!hwnd || !IsWindow(hwnd)) return FALSE;
    DWORD desired = exclude ? WDA_EXCLUDEFROMCAPTURE : WDA_NONE;
    if (SetWindowDisplayAffinity(hwnd, desired)) return TRUE;
    DWORD err = GetLastError();
    DWORD now = GetTickCount();
    if (now - g_lastFailLog > 3000) {
        g_lastFailLog = now;
        LogDll("Affinity FAIL hwnd=%llu hide=%d err=%lu",
            (unsigned long long)hwnd, (int)exclude, (unsigned long long)err);
    }
    return FALSE;
}

static BOOL IsSkippableClass(HWND hwnd) {
    wchar_t cls[64] = { 0 };
    GetClassNameW(hwnd, cls, 64);
    return lstrcmpW(cls, L"#32768") == 0 ||
           lstrcmpW(cls, L"tooltips_class32") == 0;
}

static void ApplyTree(HWND hwnd, BOOL hide) {
    if (!hwnd || !IsWindow(hwnd)) return; if (!hide && !IsWindowVisible(hwnd)) return;
    SetAffinitySmart(hwnd, hide);
    HWND child = nullptr;
    while ((child = FindWindowExW(hwnd, child, nullptr, nullptr)) != nullptr)
        ApplyTree(child, hide);
    HWND owned = GetWindow(hwnd, GW_OWNER);
    if (owned && IsWindow(owned)) ApplyTree(owned, hide);
}

struct ApplyCtx { BOOL hide; int count; };

static BOOL CALLBACK ApplyEnumProc(HWND hwnd, LPARAM lp) {
    ApplyCtx* c = (ApplyCtx*)lp;
    DWORD pid = 0;
    GetWindowThreadProcessId(hwnd, &pid); if (!c->hide && !IsWindowVisible(hwnd)) return TRUE;
    if (pid != GetCurrentProcessId()) return TRUE;
    SetAffinitySmart(hwnd, c->hide);
    c->count++;
    return TRUE;
}

static int ApplyAll(BOOL hide) {
    ApplyCtx ctx;
    ctx.hide = hide;
    ctx.count = 0;
    EnumWindows(ApplyEnumProc, (LPARAM)&ctx);
    return ctx.count;
}

DWORD WINAPI Worker(LPVOID) {
    wchar_t name[64];
    wsprintfW(name, L"Local\\PiousHiderHide_%lu",
        (unsigned long)GetCurrentProcessId());

    HANDLE hEvent = nullptr;
    while (!hEvent) {
        hEvent = OpenEventW(SYNCHRONIZE, FALSE, name);
        if (!hEvent) Sleep(500);
    }

    LogDll("ATTACHED");

    BOOL  wasHiding = FALSE;
    DWORD lastApply = 0;

    while (TRUE) {
        DWORD r = WaitForSingleObject(hEvent, 0);
        BOOL shouldHide = (r == WAIT_OBJECT_0);
        DWORD now = GetTickCount();

        if (shouldHide != wasHiding) {
            int n = ApplyAll(shouldHide);
            wasHiding = shouldHide;
            lastApply = now;
            LogDll("STATE %s windows=%d", shouldHide ? "HIDE" : "UNHIDE", n);
        } else if (shouldHide && (now - lastApply) > 1000) {
            ApplyAll(TRUE);
            lastApply = now;
        }

        Sleep(200);
    }
    return 0;
}

BOOL APIENTRY DllMain(HMODULE hModule, DWORD reason, LPVOID) {
    if (reason == DLL_PROCESS_ATTACH) {
        DisableThreadLibraryCalls(hModule);
        InitLogPath(hModule);
        CreateThread(nullptr, 0, Worker, nullptr, 0, nullptr);
    }
    return TRUE;
}






