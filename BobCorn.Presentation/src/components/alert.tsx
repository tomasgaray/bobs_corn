import Swal from "sweetalert2";

const Toast = Swal.mixin({
    toast: true,
    position: 'top-end',
    showConfirmButton: false,
    timer: 5000,
    customClass:{
        container:'zIndex'
    },
    timerProgressBar: true,
    didOpen: (toast) => {
      toast.addEventListener('mouseenter', Swal.stopTimer)
      toast.addEventListener('mouseleave', Swal.resumeTimer)
    }
  })
  


export function showSuccess(message:string) {
    Toast.fire({
        icon: 'success',
        title: message
      })
}

export  function showError(message:string) {
    Toast.fire({
        icon: 'error',
        title: message
      })
}

