function reload() {
    setTimeout(function () {
        location.reload();
    }, 2000);
}
function toast(type, ms) {
    if (type == "success")
        toastr.success(ms)
    else
        toastr.error(ms)
}
$().ready(function () {
    // Login Form AJAX
    $('#formLogin').submit(function (e) {
        e.preventDefault();
        var button = $(this).find('[type="submit"]');
        var text = button.html();
        button.prop('disabled', true).text('Đang đăng nhập');
        $.ajax({
            url: '/Account/Login',
            type: 'POST',
            data: new FormData(this),
            cache: false,
            contentType: false,
            processData: false,
            success: function (data) {
                if (data.check) {
                    toast('success', data.ms);
                    reload();
                } else {
                    toast('error', data.ms);
                    button.prop('disabled', false).text(text);
                }
            },
            error: function () {
                toast('error', 'Đã có lỗi xảy ra, vui lòng thử lại sau!');
                button.prop('disabled', false).text(text);
            }
        });
    });

    // Register Form AJAX
    $('#formRegister').submit(function (e) {
        e.preventDefault();
        var button = $(this).find('[type="submit"]');
        var text = button.html();
        button.prop('disabled', true).text('Đang đăng ký');
        $.ajax({
            url: '/Account/Register',
            type: 'POST',
            data: new FormData(this),
            cache: false,
            contentType: false,
            processData: false,
            success: function (data) {
                if (data.check) {
                    toast('success', data.ms);
                    if (data.redirect) {
                        setTimeout(function () {
                            window.location.href = data.redirect;
                        }, 1500);
                    } else {
                        reload();
                    }
                } else {
                    toast('error', data.ms);
                    button.prop('disabled', false).text(text);
                }
            },
            error: function () {
                toast('error', 'Đã có lỗi xảy ra, vui lòng thử lại sau!');
                button.prop('disabled', false).text(text);
            }
        });
    });
});