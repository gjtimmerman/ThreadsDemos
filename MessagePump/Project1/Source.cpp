#include <string.h>
#include <windows.h>

LRESULT CALLBACK WindowProc(HWND hWnd, UINT uMsg, WPARAM wParam, LPARAM lParam)
{
	if (uMsg == WM_CLOSE)
		PostQuitMessage(0);
	return DefWindowProc(hWnd, uMsg, wParam, lParam);
}


int __stdcall WinMain(HINSTANCE instance, HINSTANCE previnstance, LPSTR cmdline, int nShowCmd)
{
	WNDCLASS wc = {};
	wc.hInstance = instance;
	wc.lpfnWndProc = WindowProc;
	wc.lpszClassName = "MyWindowClass";
	DWORD regret = RegisterClass(&wc);
	if (regret == 0)
	{
		DWORD dw = GetLastError();
		return 0;
	}
	HWND hWnd = CreateWindowEx(0, "MyWindowClass", "This is my Window!", WS_OVERLAPPEDWINDOW, CW_USEDEFAULT, CW_USEDEFAULT, CW_USEDEFAULT, CW_USEDEFAULT, NULL, NULL, instance, NULL);
	if (hWnd == 0)
	{
		DWORD dw = GetLastError();
		return 0;
	}
	ShowWindow(hWnd, nShowCmd);

	MSG msg;
	int i = 0;
	while (GetMessage(&msg, NULL, 0, 0))
	{
		char s[40];
		wsprintf(s, "%d", i++);
		strcat_s(s, " Message received\n");
		OutputDebugString(s);
		DispatchMessage(&msg);
	}
	OutputDebugString("Finished\n");
	return 0;
}